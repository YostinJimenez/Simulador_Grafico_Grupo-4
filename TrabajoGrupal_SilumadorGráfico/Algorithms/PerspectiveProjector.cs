using System;
using System.Collections.Generic;
using System.Drawing;
using TrabajoGrupal_SilumadorGráfico.Models;

namespace TrabajoGrupal_SilumadorGráfico.Algorithms
{
    /// <summary>
    /// Basic 3D perspective projection of a circuit road stretch and 3D vehicle using software rasterization.
    /// </summary>
    public static class PerspectiveProjector
    {
        private struct Vec3
        {
            public double X;
            public double Y;
            public double Z;

            public Vec3(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }
        }

        private class Face3D
        {
            public Vec3[] Vertices;
            public Color FillColor;
            public Color BorderColor;
            public double AverageCameraDepth;
        }

        private const double CameraHeight = 56.0;
        private const double CameraBackOffset = 52.0;
        private const double CameraPitchDegrees = 12.0;
        private const double NearPlaneZ = 14.0;

        public static void RenderStretch3D(
            PixelCanvas canvas,
            TrajectoryController trajectory,
            Vehicle vehicle,
            double focalLength,
            bool chaseCamera)
        {
            double pitchRad = CameraPitchDegrees * Math.PI / 180.0;
            double centerX = canvas.Width * 0.5;
            double centerY = canvas.Height * 0.50;

            int horizonY = (int)Math.Round(centerY - focalLength * Math.Tan(pitchRad));
            Color skyColor = Color.FromArgb(196, 224, 250);
            Color groundColor = Color.FromArgb(192, 222, 184);

            canvas.ClearHorizon(skyColor, groundColor, horizonY);

            RectangleF viewport = new RectangleF(0f, 0f, canvas.Width - 1, canvas.Height - 1);

            if (horizonY >= 0 && horizonY < canvas.Height)
            {
                RasterAlgorithms.DrawLineBresenham(canvas, 0, horizonY, canvas.Width - 1, horizonY, Color.FromArgb(145, 178, 152));
            }

            // Perspective reference ground grid
            DrawGroundGrid(canvas, viewport, focalLength, pitchRad, centerX, centerY);

            // Build 3D centerline points of the active road stretch
            List<Vec3> roadCenterline = new List<Vec3>();
            Vec3 vehiclePos3D = new Vec3(0.0, 0.0, 38.0);
            double vehicleRelYaw = 0.0;
            bool showVehicle = true;

            BuildRoadStretchFromTrajectory(
                trajectory,
                vehicle,
                chaseCamera,
                roadCenterline,
                out vehiclePos3D,
                out vehicleRelYaw,
                out showVehicle);

            // Compute road slice normals
            int pointCount = roadCenterline.Count;
            if (pointCount >= 2)
            {
                Vec3[] normals = new Vec3[pointCount];
                for (int i = 0; i < pointCount; i++)
                {
                    Vec3 a = roadCenterline[Math.Max(0, i - 1)];
                    Vec3 b = roadCenterline[Math.Min(pointCount - 1, i + 1)];
                    double tx = b.X - a.X;
                    double tz = b.Z - a.Z;
                    double len = Math.Sqrt(tx * tx + tz * tz);
                    if (len < 1e-6)
                    {
                        normals[i] = new Vec3(1.0, 0.0, 0.0);
                    }
                    else
                    {
                        tx /= len;
                        tz /= len;
                        // Right-hand normal on X-Z ground plane when forward is +Z
                        normals[i] = new Vec3(tz, 0.0, -tx);
                    }
                }

                const double roadHalfWidth = 28.0;
                const double curbWidth = 4.5;

                // Painter's order: draw road slices from farthest to nearest
                for (int i = pointCount - 2; i >= 0; i--)
                {
                    Vec3 c0 = roadCenterline[i];
                    Vec3 c1 = roadCenterline[i + 1];
                    Vec3 n0 = normals[i];
                    Vec3 n1 = normals[i + 1];

                    Vec3 r0Left = new Vec3(c0.X - n0.X * roadHalfWidth, 0.0, c0.Z - n0.Z * roadHalfWidth);
                    Vec3 r0Right = new Vec3(c0.X + n0.X * roadHalfWidth, 0.0, c0.Z + n0.Z * roadHalfWidth);
                    Vec3 r1Right = new Vec3(c1.X + n1.X * roadHalfWidth, 0.0, c1.Z + n1.Z * roadHalfWidth);
                    Vec3 r1Left = new Vec3(c1.X - n1.X * roadHalfWidth, 0.0, c1.Z - n1.Z * roadHalfWidth);

                    Color asphaltColor = (i % 2 == 0)
                        ? Color.FromArgb(90, 95, 104)
                        : Color.FromArgb(80, 85, 94);

                    FillProjectedQuad(
                        canvas,
                        viewport,
                        r0Left, r0Right, r1Right, r1Left,
                        asphaltColor,
                        Color.Empty,
                        focalLength, pitchRad, centerX, centerY);

                    // Left and right racing curbs
                    double outerHalf = roadHalfWidth + curbWidth;
                    Vec3 curb0LeftOut = new Vec3(c0.X - n0.X * outerHalf, 0.2, c0.Z - n0.Z * outerHalf);
                    Vec3 curb1LeftOut = new Vec3(c1.X - n1.X * outerHalf, 0.2, c1.Z - n1.Z * outerHalf);
                    Vec3 curb0RightOut = new Vec3(c0.X + n0.X * outerHalf, 0.2, c0.Z + n0.Z * outerHalf);
                    Vec3 curb1RightOut = new Vec3(c1.X + n1.X * outerHalf, 0.2, c1.Z + n1.Z * outerHalf);

                    Color curbColor = (i % 2 == 0)
                        ? Color.FromArgb(210, 52, 52)
                        : Color.FromArgb(242, 242, 242);

                    FillProjectedQuad(
                        canvas, viewport,
                        curb0LeftOut, r0Left, r1Left, curb1LeftOut,
                        curbColor, Color.Empty,
                        focalLength, pitchRad, centerX, centerY);

                    FillProjectedQuad(
                        canvas, viewport,
                        r0Right, curb0RightOut, curb1RightOut, r1Right,
                        curbColor, Color.Empty,
                        focalLength, pitchRad, centerX, centerY);

                    // Center lane dash on alternating slices
                    if (i % 2 == 0)
                    {
                        Vec3 dash0 = new Vec3(c0.X, 0.3, c0.Z);
                        Vec3 dash1 = new Vec3(c1.X, 0.3, c1.Z);
                        DrawProjectedLine(
                            canvas, viewport,
                            dash0, dash1,
                            Color.FromArgb(250, 220, 90),
                            focalLength, pitchRad, centerX, centerY);
                    }

                    // Vertical roadside marker posts every 3 slices
                    if (i % 3 == 0)
                    {
                        double postOffset = outerHalf + 3.0;
                        Vec3 leftPostBase = new Vec3(c0.X - n0.X * postOffset, 0.0, c0.Z - n0.Z * postOffset);
                        Vec3 leftPostTop = new Vec3(leftPostBase.X, 11.0, leftPostBase.Z);
                        DrawProjectedLine(
                            canvas, viewport,
                            leftPostBase, leftPostTop,
                            Color.FromArgb(95, 70, 45),
                            focalLength, pitchRad, centerX, centerY);

                        Vec3 rightPostBase = new Vec3(c0.X + n0.X * postOffset, 0.0, c0.Z + n0.Z * postOffset);
                        Vec3 rightPostTop = new Vec3(rightPostBase.X, 11.0, rightPostBase.Z);
                        DrawProjectedLine(
                            canvas, viewport,
                            rightPostBase, rightPostTop,
                            Color.FromArgb(95, 70, 45),
                            focalLength, pitchRad, centerX, centerY);
                    }
                }
            }

            if (showVehicle)
            {
                double scale = (vehicle != null) ? vehicle.Scale : 1.0;
                Color bodyColor = (vehicle != null) ? vehicle.BodyColor : Color.FromArgb(215, 48, 48);
                RenderVehicle3D(
                    canvas,
                    viewport,
                    vehiclePos3D,
                    vehicleRelYaw,
                    scale,
                    bodyColor,
                    focalLength,
                    pitchRad,
                    centerX,
                    centerY);
            }
        }

        private static void DrawGroundGrid(
            PixelCanvas canvas,
            RectangleF viewport,
            double focalLength,
            double pitchRad,
            double centerX,
            double centerY)
        {
            Color gridColor = Color.FromArgb(174, 206, 166);
            for (int x = -160; x <= 160; x += 80)
            {
                if (x == 0) continue;
                DrawProjectedLine(
                    canvas, viewport,
                    new Vec3(x, 0.0, 0.0),
                    new Vec3(x, 0.0, 260.0),
                    gridColor, focalLength, pitchRad, centerX, centerY);
            }

            for (int z = 30; z <= 250; z += 55)
            {
                DrawProjectedLine(
                    canvas, viewport,
                    new Vec3(-180.0, 0.0, z),
                    new Vec3(180.0, 0.0, z),
                    gridColor, focalLength, pitchRad, centerX, centerY);
            }
        }

        private static void BuildRoadStretchFromTrajectory(
            TrajectoryController trajectory,
            Vehicle vehicle,
            bool chaseCamera,
            List<Vec3> roadCenterline,
            out Vec3 vehiclePos3D,
            out double vehicleRelYaw,
            out bool showVehicle)
        {
            roadCenterline.Clear();
            vehiclePos3D = new Vec3(0.0, 0.0, 36.0);
            vehicleRelYaw = 0.0;
            showVehicle = true;

            if (trajectory == null || trajectory.SampledPoints.Count < 2 || trajectory.TotalLength < 5.0)
            {
                for (int k = 0; k <= 22; k++)
                {
                    roadCenterline.Add(new Vec3(0.0, 0.0, k * 11.0));
                }
                return;
            }

            const int maxSlices = 24;
            const double sliceStep = 11.0;
            double totalLen = trajectory.TotalLength;
            bool closed = trajectory.IsClosedLoop();

            double baseDistance;
            if (chaseCamera)
            {
                baseDistance = trajectory.CurrentDistance - 36.0;
                if (baseDistance < 0.0)
                {
                    baseDistance = closed ? (baseDistance % totalLen + totalLen) % totalLen : 0.0;
                }
            }
            else
            {
                baseDistance = 0.0;
            }

            PointF camOrigin2D;
            double camAngle2D;
            trajectory.GetPoseAtDistance(baseDistance, out camOrigin2D, out camAngle2D);

            double cosA = Math.Cos(camAngle2D);
            double sinA = Math.Sin(camAngle2D);

            for (int k = 0; k <= maxSlices; k++)
            {
                double s = baseDistance + k * sliceStep;
                PointF p2D;
                double dummyAngle;

                if (s > totalLen)
                {
                    if (closed)
                    {
                        s = s % totalLen;
                        trajectory.GetPoseAtDistance(s, out p2D, out dummyAngle);
                    }
                    else
                    {
                        double extra = s - totalLen;
                        PointF endPos;
                        double endAngle;
                        trajectory.GetPoseAtDistance(totalLen, out endPos, out endAngle);
                        p2D = new PointF(
                            (float)(endPos.X + extra * Math.Cos(endAngle)),
                            (float)(endPos.Y + extra * Math.Sin(endAngle)));
                    }
                }
                else
                {
                    trajectory.GetPoseAtDistance(s, out p2D, out dummyAngle);
                }

                double dx = p2D.X - camOrigin2D.X;
                double dy = p2D.Y - camOrigin2D.Y;

                // Forward axis (+Z) along camAngle2D; lateral right (+X) perpendicular in 2D screen space
                double wz = dx * cosA + dy * sinA;
                double wx = -dx * sinA + dy * cosA;

                roadCenterline.Add(new Vec3(wx, 0.0, wz));
            }

            if (vehicle != null)
            {
                double vdx = vehicle.Position.X - camOrigin2D.X;
                double vdy = vehicle.Position.Y - camOrigin2D.Y;
                double vz = vdx * cosA + vdy * sinA;
                double vx = -vdx * sinA + vdy * cosA;

                vehiclePos3D = new Vec3(vx, 0.0, vz);
                vehicleRelYaw = vehicle.AngleRadians - camAngle2D;
                showVehicle = (vz > -20.0 && vz < 300.0);
            }
        }

        private static void RenderVehicle3D(
            PixelCanvas canvas,
            RectangleF viewport,
            Vec3 basePos,
            double yawRadians,
            double scale,
            Color bodyColor,
            double focalLength,
            double pitchRad,
            double centerX,
            double centerY)
        {
            List<Face3D> faces = new List<Face3D>();

            double s = Math.Max(0.5, Math.Min(1.8, scale));
            Color darkBorder = Color.FromArgb(60, 20, 20);
            Color sideBody = DarkenColor(bodyColor, 0.84);
            Color rearBody = DarkenColor(bodyColor, 0.75);
            Color topBody = LightenColor(bodyColor, 1.10);

            // Lower chassis box: local x in [-8, 8], y in [2, 8.5], z in [-13, 13]
            AddBoxFaces(
                faces, basePos, yawRadians, s,
                -8.0, 8.0, 2.0, 8.5, -13.0, 13.0,
                topBody, sideBody, rearBody, darkBorder, pitchRad);

            // Upper cabin box: local x in [-6.2, 6.2], y in [8.5, 13.8], z in [-6.0, 5.0]
            Color roofColor = Color.FromArgb(236, 240, 246);
            Color glassSide = Color.FromArgb(125, 195, 232);
            Color glassRear = Color.FromArgb(105, 175, 215);
            Color cabinBorder = Color.FromArgb(55, 70, 90);
            AddBoxFaces(
                faces, basePos, yawRadians, s,
                -6.2, 6.2, 8.5, 13.8, -6.0, 5.0,
                roofColor, glassSide, glassRear, cabinBorder, pitchRad);

            // Four wheel boxes
            Color wheelTop = Color.FromArgb(45, 48, 54);
            Color wheelSide = Color.FromArgb(30, 32, 38);
            Color wheelBorder = Color.FromArgb(18, 18, 22);
            AddBoxFaces(faces, basePos, yawRadians, s, -9.5, -7.8, 0.0, 4.2, -10.5, -5.0, wheelTop, wheelSide, wheelSide, wheelBorder, pitchRad);
            AddBoxFaces(faces, basePos, yawRadians, s, 7.8, 9.5, 0.0, 4.2, -10.5, -5.0, wheelTop, wheelSide, wheelSide, wheelBorder, pitchRad);
            AddBoxFaces(faces, basePos, yawRadians, s, -9.5, -7.8, 0.0, 4.2, 5.0, 10.5, wheelTop, wheelSide, wheelSide, wheelBorder, pitchRad);
            AddBoxFaces(faces, basePos, yawRadians, s, 7.8, 9.5, 0.0, 4.2, 5.0, 10.5, wheelTop, wheelSide, wheelSide, wheelBorder, pitchRad);

            // Sort 3D faces back-to-front by average camera-space Z depth
            faces.Sort(CompareFacesBackToFront);

            for (int i = 0; i < faces.Count; i++)
            {
                Face3D f = faces[i];
                FillProjectedQuad(
                    canvas,
                    viewport,
                    f.Vertices[0], f.Vertices[1], f.Vertices[2], f.Vertices[3],
                    f.FillColor,
                    f.BorderColor,
                    focalLength,
                    pitchRad,
                    centerX,
                    centerY);
            }
        }

        private static int CompareFacesBackToFront(Face3D a, Face3D b)
        {
            return b.AverageCameraDepth.CompareTo(a.AverageCameraDepth);
        }

        private static void AddBoxFaces(
            List<Face3D> faces,
            Vec3 origin,
            double yaw,
            double scale,
            double x0, double x1,
            double y0, double y1,
            double z0, double z1,
            Color topColor,
            Color sideColor,
            Color frontBackColor,
            Color borderColor,
            double pitchRad)
        {
            Vec3 p000 = TransformLocal3D(origin, yaw, scale, x0, y0, z0);
            Vec3 p100 = TransformLocal3D(origin, yaw, scale, x1, y0, z0);
            Vec3 p110 = TransformLocal3D(origin, yaw, scale, x1, y1, z0);
            Vec3 p010 = TransformLocal3D(origin, yaw, scale, x0, y1, z0);

            Vec3 p001 = TransformLocal3D(origin, yaw, scale, x0, y0, z1);
            Vec3 p101 = TransformLocal3D(origin, yaw, scale, x1, y0, z1);
            Vec3 p111 = TransformLocal3D(origin, yaw, scale, x1, y1, z1);
            Vec3 p011 = TransformLocal3D(origin, yaw, scale, x0, y1, z1);

            // Back (-Z), Front (+Z), Left (-X), Right (+X), Top (+Y)
            faces.Add(CreateFace(p000, p100, p110, p010, frontBackColor, borderColor, pitchRad));
            faces.Add(CreateFace(p101, p001, p011, p111, frontBackColor, borderColor, pitchRad));
            faces.Add(CreateFace(p001, p000, p010, p011, sideColor, borderColor, pitchRad));
            faces.Add(CreateFace(p100, p101, p111, p110, sideColor, borderColor, pitchRad));
            faces.Add(CreateFace(p010, p110, p111, p011, topColor, borderColor, pitchRad));
        }

        private static Face3D CreateFace(
            Vec3 v0, Vec3 v1, Vec3 v2, Vec3 v3,
            Color fill, Color border, double pitchRad)
        {
            Face3D face = new Face3D();
            face.Vertices = new Vec3[] { v0, v1, v2, v3 };
            face.FillColor = fill;
            face.BorderColor = border;

            double zSum =
                WorldToCamera(v0, pitchRad).Z +
                WorldToCamera(v1, pitchRad).Z +
                WorldToCamera(v2, pitchRad).Z +
                WorldToCamera(v3, pitchRad).Z;
            face.AverageCameraDepth = zSum * 0.25;
            return face;
        }

        private static Vec3 TransformLocal3D(Vec3 origin, double yaw, double scale, double lx, double ly, double lz)
        {
            double sx = lx * scale;
            double sy = ly * scale;
            double sz = lz * scale;

            // Rotate in X-Z plane by yaw (yaw > 0 turns +Z toward +X)
            double cosY = Math.Cos(yaw);
            double sinY = Math.Sin(yaw);

            double wx = origin.X + sx * cosY + sz * sinY;
            double wy = origin.Y + sy;
            double wz = origin.Z - sx * sinY + sz * cosY;

            return new Vec3(wx, wy, wz);
        }

        private static Vec3 WorldToCamera(Vec3 world, double pitchRad)
        {
            double dx = world.X;
            double dy = world.Y - CameraHeight;
            double dz = world.Z + CameraBackOffset;

            double cosP = Math.Cos(pitchRad);
            double sinP = Math.Sin(pitchRad);

            double xc = dx;
            double yc = dy * cosP + dz * sinP;
            double zc = -dy * sinP + dz * cosP;

            return new Vec3(xc, yc, zc);
        }

        private static bool TryProjectCameraPoint(
            Vec3 camPt,
            double focalLength,
            double centerX,
            double centerY,
            out PointF screenPt)
        {
            if (camPt.Z < NearPlaneZ)
            {
                screenPt = PointF.Empty;
                return false;
            }

            double sx = centerX + (camPt.X * focalLength) / camPt.Z;
            double sy = centerY - (camPt.Y * focalLength) / camPt.Z;
            screenPt = new PointF((float)sx, (float)sy);
            return true;
        }

        private static void DrawProjectedLine(
            PixelCanvas canvas,
            RectangleF viewport,
            Vec3 w0,
            Vec3 w1,
            Color color,
            double focalLength,
            double pitchRad,
            double centerX,
            double centerY)
        {
            Vec3 c0 = WorldToCamera(w0, pitchRad);
            Vec3 c1 = WorldToCamera(w1, pitchRad);

            if (c0.Z < NearPlaneZ && c1.Z < NearPlaneZ)
            {
                return;
            }

            // Clip against 3D near plane Z = NearPlaneZ before perspective division
            if (c0.Z < NearPlaneZ)
            {
                double t = (NearPlaneZ - c0.Z) / (c1.Z - c0.Z);
                c0 = new Vec3(c0.X + t * (c1.X - c0.X), c0.Y + t * (c1.Y - c0.Y), NearPlaneZ);
            }
            else if (c1.Z < NearPlaneZ)
            {
                double t = (NearPlaneZ - c1.Z) / (c0.Z - c1.Z);
                c1 = new Vec3(c1.X + t * (c0.X - c1.X), c1.Y + t * (c0.Y - c1.Y), NearPlaneZ);
            }

            PointF s0;
            PointF s1;
            if (!TryProjectCameraPoint(c0, focalLength, centerX, centerY, out s0) ||
                !TryProjectCameraPoint(c1, focalLength, centerX, centerY, out s1))
            {
                return;
            }

            PointF clip0;
            PointF clip1;
            if (ClippingAlgorithms.ClipLineCohenSutherland(s0, s1, viewport, out clip0, out clip1))
            {
                RasterAlgorithms.DrawLineBresenham(
                    canvas,
                    (int)Math.Round(clip0.X),
                    (int)Math.Round(clip0.Y),
                    (int)Math.Round(clip1.X),
                    (int)Math.Round(clip1.Y),
                    color);
            }
        }

        private static void FillProjectedQuad(
            PixelCanvas canvas,
            RectangleF viewport,
            Vec3 w0, Vec3 w1, Vec3 w2, Vec3 w3,
            Color fillColor,
            Color borderColor,
            double focalLength,
            double pitchRad,
            double centerX,
            double centerY)
        {
            List<Vec3> camPoly = new List<Vec3>(4)
            {
                WorldToCamera(w0, pitchRad),
                WorldToCamera(w1, pitchRad),
                WorldToCamera(w2, pitchRad),
                WorldToCamera(w3, pitchRad)
            };

            List<Vec3> nearClipped = ClipPolygonNearPlane(camPoly, NearPlaneZ);
            if (nearClipped.Count < 3)
            {
                return;
            }

            List<PointF> screenPoly = new List<PointF>(nearClipped.Count);
            for (int i = 0; i < nearClipped.Count; i++)
            {
                PointF sp;
                if (TryProjectCameraPoint(nearClipped[i], focalLength, centerX, centerY, out sp))
                {
                    screenPoly.Add(sp);
                }
            }

            if (screenPoly.Count < 3)
            {
                return;
            }

            List<PointF> clipped2D = ClippingAlgorithms.ClipPolygonSutherlandHodgman(screenPoly, viewport);
            if (clipped2D.Count < 3)
            {
                return;
            }

            FillAlgorithms.ScanlineFillPolygon(canvas, clipped2D, fillColor);
            if (borderColor != Color.Empty)
            {
                RasterAlgorithms.DrawPolygonOutline(canvas, clipped2D, borderColor);
            }
        }

        private static List<Vec3> ClipPolygonNearPlane(List<Vec3> input, double nearZ)
        {
            List<Vec3> output = new List<Vec3>();
            if (input.Count == 0)
            {
                return output;
            }

            Vec3 prev = input[input.Count - 1];
            bool prevInside = prev.Z >= nearZ;

            for (int i = 0; i < input.Count; i++)
            {
                Vec3 curr = input[i];
                bool currInside = curr.Z >= nearZ;

                if (currInside)
                {
                    if (!prevInside)
                    {
                        double t = (nearZ - prev.Z) / (curr.Z - prev.Z);
                        output.Add(new Vec3(
                            prev.X + t * (curr.X - prev.X),
                            prev.Y + t * (curr.Y - prev.Y),
                            nearZ));
                    }
                    output.Add(curr);
                }
                else if (prevInside)
                {
                    double t = (nearZ - prev.Z) / (curr.Z - prev.Z);
                    output.Add(new Vec3(
                        prev.X + t * (curr.X - prev.X),
                        prev.Y + t * (curr.Y - prev.Y),
                        nearZ));
                }

                prev = curr;
                prevInside = currInside;
            }

            return output;
        }

        private static Color DarkenColor(Color c, double factor)
        {
            int r = Math.Max(0, Math.Min(255, (int)Math.Round(c.R * factor)));
            int g = Math.Max(0, Math.Min(255, (int)Math.Round(c.G * factor)));
            int b = Math.Max(0, Math.Min(255, (int)Math.Round(c.B * factor)));
            return Color.FromArgb(r, g, b);
        }

        private static Color LightenColor(Color c, double factor)
        {
            int r = Math.Max(0, Math.Min(255, (int)Math.Round(c.R * factor)));
            int g = Math.Max(0, Math.Min(255, (int)Math.Round(c.G * factor)));
            int b = Math.Max(0, Math.Min(255, (int)Math.Round(c.B * factor)));
            return Color.FromArgb(r, g, b);
        }
    }
}
