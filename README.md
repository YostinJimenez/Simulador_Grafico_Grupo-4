# Simulador Vehicular 2D/3D - Computación Gráfica

Aplicación interactiva desarrollada en **C# Windows Forms (.NET Framework 4.7.2)** bajo principios de Programación Orientada a Objetos para el diseño de circuitos viales, modelado geométrico de un vehículo, simulación sobre trayectorias paramétricas, recorte bidimensional y proyección básica en perspectiva 3D.

## Cumplimiento de Restricciones Gráficas

Todo el renderizado de las vistas 2D y 3D se realiza a nivel de píxel sobre un búfer propio en memoria (`PixelCanvas`) transferido a `Bitmap` mediante `Bitmap.LockBits` y `Marshal.Copy`. No se utilizan primitivas ni transformaciones predefinidas de `System.Drawing.Graphics` (`DrawLine`, `DrawEllipse`, `DrawPolygon`, `FillPolygon`, `DrawBezier`, `SetClip`, `TranslateTransform`, `RotateTransform`, `ScaleTransform` ni `Drawing2D.Matrix`).

## Algoritmos Implementados

| Módulo | Algoritmos Propios | Archivo Fuente |
| :--- | :--- | :--- |
| **Búfer de Píxeles** | Escritura directa `PutPixel(x, y, color)` sobre arreglo `int[]` ARGB de 32 bits | `Models/PixelCanvas.cs` |
| **Discretización 2D** | Línea DDA, Línea Bresenham, Circunferencia de Punto Medio, Elipse de Punto Medio | `Algorithms/RasterAlgorithms.cs` |
| **Relleno de Regiones** | Relleno de polígonos por Scanline y Flood Fill iterativo de 4 vecinos (`Stack<Point>`) | `Algorithms/FillAlgorithms.cs` |
| **Transformaciones 2D** | Matrices homogéneas 3×3 ($T$, $R$, $S$), multiplicación matricial propia y transformación $P' = M \cdot P$ | `Algorithms/Matrix3x3.cs` |
| **Curvas Paramétricas** | Polilínea lineal, Curva de Bézier (De Casteljau) y Curva B-Spline Cúbica Uniforme | `Algorithms/CurveAlgorithms.cs` |
| **Recorte 2D** | Cohen-Sutherland (segmentos) y Sutherland-Hodgman (polígonos) | `Algorithms/ClippingAlgorithms.cs` |
| **Perspectiva 3D** | Transformación de cámara, recorte contra plano cercano y proyección $x_p = c_x + \frac{X_c \cdot d}{Z_c}$ | `Algorithms/PerspectiveProjector.cs` |

## Estructura del Proyecto

```text
TrabajoGrupal_SilumadorGráfico/
├── TrabajoGrupal_SilumadorGráfico.sln
├── README.md
├── docs/
│   ├── INFORME_PROYECTO.md
│   ├── GUIA_SUSTENTACION.md
│   └── evidencias/
│       ├── 01_circuito_primitivas_y_relleno.png
│       ├── 02_simulacion_bezier_vehiculo.png
│       ├── 03_bspline_y_recorte_activo.png
│       ├── 04_proyeccion_perspectiva_3d.png
│       └── resultados_validacion.txt
└── TrabajoGrupal_SilumadorGráfico/
    ├── Algorithms/
    │   ├── ClippingAlgorithms.cs
    │   ├── CurveAlgorithms.cs
    │   ├── FillAlgorithms.cs
    │   ├── Matrix3x3.cs
    │   ├── PerspectiveProjector.cs
    │   └── RasterAlgorithms.cs
    ├── Models/
    │   ├── CircuitShape.cs
    │   ├── PixelCanvas.cs
    │   ├── SimulationScene.cs
    │   ├── TrajectoryController.cs
    │   └── Vehicle.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    ├── Program.cs
    └── VerificationRunner.cs
```

## Requisitos y Compilación

- **Sistema Operativo:** Windows 10 o Windows 11.
- **Entorno:** Visual Studio 2022 con la carga de trabajo *Desarrollo de escritorio de .NET* (.NET Framework 4.7.2).

### Compilación desde Visual Studio 2022
1. Abrir el archivo `TrabajoGrupal_SilumadorGráfico.sln`.
2. Seleccionar la configuración `Debug | Any CPU` o `Release | Any CPU`.
3. Presionar `F5` (Iniciar) o `Ctrl + Shift + B` (Compilar solución).

### Compilación y Validación por Línea de Comandos (MSBuild)
```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" .\TrabajoGrupal_SilumadorGráfico.sln /p:Configuration=Debug /v:minimal
Start-Process -FilePath .\TrabajoGrupal_SilumadorGráfico\bin\Debug\TrabajoGrupal_SilumadorGráfico.exe -ArgumentList "--verify" -Wait
```

El argumento `--verify` ejecuta la batería de 30 pruebas matemáticas (incluyendo los casos obligatorios de matrices sobre $P = (2, 3)$) y regenera automáticamente el reporte y las capturas en `docs/evidencias/`.

## Guía Rápida de Uso

1. **Diseño del Circuito:** Seleccione una herramienta en el panel izquierdo (*Línea Bresenham*, *Línea DDA*, *Círculo*, *Elipse*, *Polígono* o *Relleno Flood*). Para polígonos, agregue vértices con clic izquierdo y cierre la figura con clic derecho o con el botón **Cerrar Polígono**.
2. **Diseño de Trayectoria:** Elija **Agregar Puntos** o **Mover Puntos** para editar interactivamente el polígono de control y alterne entre **Curva Bézier**, **Curva B-Spline Cúbica** o **Polilínea**.
3. **Simulación y Vehículo:** Use **Iniciar**, **Pausar** y **Reiniciar** para animar el desplazamiento del vehículo. Ajuste en tiempo real la **Velocidad** y la **Escala del Vehículo**, observando la actualización continua de la matriz homogénea $M = T \cdot R \cdot S$ en el panel derecho.
4. **Recorte 2D:** Seleccione **Definir Ventana de Recorte** para trazar con el ratón el área rectangular y active la casilla **Activar Recorte** para visualizar el recorte exacto de líneas y polígonos.
5. **Perspectiva 3D:** Modifique el deslizador **Distancia Focal (d)** y alterne entre **Cámara de persecución** y cámara fija sobre el tramo inicial.

## Documentación Adicional

- [Informe Técnico del Proyecto](docs/INFORME_PROYECTO.md)
- [Guía de Sustentación y Defensa Oral](docs/GUIA_SUSTENTACION.md)
