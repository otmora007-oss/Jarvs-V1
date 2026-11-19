# Jarvis

Asistente de consola hecho en C# que responde a comandos de texto. Es un proyecto de práctica en el que voy aplicando prácticas de desarrollo reales: código organizado en clases, pruebas automáticas y control de versiones con Git.

## Qué hace hoy

Jarvis espera un comando escrito y responde:

| Comando | Respuesta |
|---------|-----------|
| `hola` | Saluda |
| `ayuda` | Lista los comandos disponibles |
| `fecha` | Muestra la fecha actual |
| `hora` | Muestra la hora actual |
| `salir` | Cierra el programa |

No distingue mayúsculas de minúsculas ni espacios sobrantes.

## Tecnologías

- C# y .NET 9
- xUnit para pruebas unitarias
- Visual Studio 2022

## Estructura

```
Jarvis/
├── Jarvis/          Programa principal (Program.cs y CommandProcessor.cs)
├── Jarvis.Tests/    Pruebas unitarias
└── Jarvis.sln       Solución de Visual Studio
```

`CommandProcessor` recibe un `TimeProvider` (inyección de dependencias), lo que permite probar los comandos de fecha y hora con un reloj falso.

## Cómo ejecutarlo

1. Instalar el SDK de .NET 9.
2. Abrir `Jarvis/Jarvis.sln` en Visual Studio.
3. Ejecutar el proyecto `Jarvis` con el botón verde.

O desde la terminal, dentro de la carpeta `Jarvis`:

```
dotnet run --project Jarvis
```

## Cómo correr las pruebas

Desde Visual Studio: menú **Prueba > Explorador de pruebas > Ejecutar todas las pruebas**.

O desde la terminal, dentro de la carpeta `Jarvis`:

```
dotnet test
```

## Próximos pasos

- Conectar Jarvis a una API de IA para entender frases libres
- Agregar reconocimiento y respuesta por voz
- Guardar el historial de comandos en una base de datos

## Autor

Oscar Mora