# Calculadora de sueldo en VB.NET

Ejercicio de programación de escritorio que calcula un importe neto a partir de un sueldo base, un complemento y un porcentaje de deducción. Utiliza **Visual Basic .NET y Windows Forms** y separa el cálculo de la interfaz para poder probarlo de forma independiente.

Los valores del ejercicio son ficticios. El programa no reproduce la normativa laboral o fiscal de ningún país.

## Ejecutar en Windows

Con el SDK de .NET 8 instalado, descomprime el repositorio y ejecuta [INICIAR.cmd](INICIAR.cmd). También puedes abrir [PayrollDemo.sln](PayrollDemo.sln) en Visual Studio con la carga de trabajo de escritorio .NET y seleccionar el proyecto `PayrollDemo.WinForms`.

```powershell
dotnet build PayrollDemo.sln -c Release
dotnet run --project src/PayrollDemo.WinForms -c Release --no-build
```

La interfaz muestra el ejemplo inicial. Introduce los tres parámetros en las casillas y pulsa **Calcular**. Usa **Restablecer ejemplo** para recuperar los valores originales. La aplicación acepta coma o punto decimal y rechaza los datos vacíos, negativos, fuera de límites o con precisión superior a dos decimales.

## Modelo del ejercicio

Sea B el sueldo base, C el complemento y p el porcentaje de deducción.

```text
deducción = redondear(B × p / 100, 2 decimales)
neto = B + C − deducción
```

El complemento no forma parte de la base de deducción. Se utiliza el tipo `Decimal` para evitar la aritmética binaria en los importes. La deducción se redondea al céntimo más cercano, con los puntos medios hacia fuera de cero.

| Concepto | Ejemplo original |
| --- | ---: |
| Sueldo base | 2 000,00 |
| Complemento | 500,00 |
| Porcentaje aplicado sobre la base | 13 % |
| Deducción | 260,00 |
| **Neto** | **2 240,00** |

Los importes se expresan en unidades monetarias genéricas (u. m.). Los límites didácticos del modelo son de 0 a 1 000 000 para ambos importes y de 0 a 100 para el porcentaje.

## Código y arquitectura

| Componente | Responsabilidad |
| --- | --- |
| [Calculator.vb](src/PayrollDemo.Core/Calculator.vb) | Fórmula, validación, conversión numérica, redondeo y resultado inmutable. |
| [MainForm.vb](src/PayrollDemo.WinForms/MainForm.vb) | Interfaz, eventos, mensajes de error y presentación de resultados. |
| [Program.vb](src/PayrollDemo.WinForms/Program.vb) | Punto de entrada de la aplicación Windows. |
| [Pruebas](tests/PayrollDemo.Tests/Program.vb) | Comprobaciones de resultados, límites, precisión, cultura y errores. |

Se ha adaptado un ejercicio inicial de Windows Forms basado en .NET Framework. En el código inicial, el evento de modificación de texto estaba asociado a la variable entera del sueldo base. En esta versión los eventos se conectan a los controles de entrada y se ha activado `Option Strict On`.

## Pruebas

El proyecto de consola contiene 24 pruebas sin dependencias externas. Se puede ejecutar en cualquier plataforma con el SDK .NET 8.

```sh
dotnet run --project tests/PayrollDemo.Tests -c Release
```

El [flujo de integración continua](.github/workflows/build.yml) está preparado para compilar la solución y ejecutar las pruebas en Windows. Consulta también el [protocolo de prueba manual](docs/manual-tests.md).
