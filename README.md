# TaskFlow – Gestor de tareas Kanban

## 1. Descripción del proyecto

TaskFlow es una aplicación de escritorio desarrollada en C# utilizando WPF, cuyo objetivo es facilitar la organización y gestión de tareas mediante un tablero Kanban.

La aplicación permite organizar el trabajo en diferentes columnas personalizables, crear tareas, establecer fechas de vencimiento y moverlas entre las distintas fases del proyecto.

El diseño está pensado para ofrecer una interfaz moderna, intuitiva y fácil de utilizar.

## 2. Funcionalidades principales

- **Gestión de columnas:** crear, editar y eliminar columnas.
- **Personalización:** modificar el nombre y el color de cada columna.
- **Gestión de tareas:** crear, editar y eliminar tareas.
- **Arrastrar y soltar:** mover tareas entre columnas de forma sencilla.
- **Fechas de vencimiento:** seleccionar una fecha mediante un calendario para cada tarea.
- **Indicadores de fecha:** identificar visualmente las tareas vencidas, las que vencen hoy y las próximas a vencer.
- **Vista ampliada:** consultar la descripción completa de una tarea haciendo clic sobre su tarjeta.
- **Contador de tareas:** visualizar cuántas tareas contiene cada columna.
- **Guardado automático:** almacenar los datos del tablero en un archivo JSON para conservar la información al cerrar la aplicación.

## 3. Tecnologías utilizadas

- **C#:** lenguaje de programación principal.
- **WPF (Windows Presentation Foundation):** desarrollo de la interfaz gráfica.
- **XAML:** definición de los elementos visuales y estilos.
- **JSON:** almacenamiento persistente de los datos.
- **Visual Studio:** entorno de desarrollo.

## 4. Estructura de la solución

La solución está dividida en dos proyectos:

### AppTablero
Proyecto principal que contiene la aplicación WPF y la ventana principal desde la que se utiliza el gestor de tareas.

### Componentes.Tareas
Biblioteca de componentes WPF que contiene la lógica del tablero, las tarjetas de tareas y las clases utilizadas para gestionar la información.

Principales clases:

- `TableroTareas`: controla el funcionamiento del tablero y sus columnas.
- `TarjetaTarea`: representa visualmente cada tarea.
- `TableroDatos`: almacena las columnas del tablero.
- `ColumnaDatos`: representa una columna y sus tareas.
- `TareaDatos`: almacena la información de cada tarea.

## 5. Almacenamiento de datos

La información se guarda automáticamente en formato JSON en la carpeta local de datos de la aplicación:

`%LOCALAPPDATA%\AppTablero\tablero.json`

De esta manera, las tareas y columnas se conservan al cerrar y volver a iniciar el programa.

## 6. Ejecución del proyecto

1. Abrir la solución `TableroTareas.sln` con Visual Studio.
2. Comprobar que los dos proyectos están incluidos en la solución.
3. Establecer `AppTablero` como proyecto de inicio.
4. Compilar la solución.
5. Ejecutar la aplicación.

## 7. Autor

Proyecto desarrollado como práctica de programación en el ciclo formativo de Desarrollo de Aplicaciones Multiplataforma (DAM).
