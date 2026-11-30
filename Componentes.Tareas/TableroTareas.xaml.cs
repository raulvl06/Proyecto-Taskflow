using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Componentes.Tareas
{
    public partial class TableroTareas : UserControl
    {
        private readonly string carpetaDatos =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AppTablero");

        private string RutaArchivo =>
            Path.Combine(carpetaDatos, "tablero.json");

        private TableroDatos tablero = new TableroDatos();

        private readonly string[] colores =
        {
            "#64748B", "#2563EB", "#7C3AED", "#059669",
            "#D97706", "#DC2626", "#DB2777", "#0891B2"
        };

        public TableroTareas()
        {
            InitializeComponent();
            CargarTareas();
        }

        // CREACIÓN Y EDICIÓN DE COLUMNAS

        private void NuevaColumna_Click(object sender, RoutedEventArgs e)
        {
            MostrarDialogoColumna(null);
        }

        private void CrearColumna(string nombre, string color)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return;

            ColumnaDatos columna = new ColumnaDatos
            {
                Id = Guid.NewGuid().ToString(),
                Nombre = nombre.Trim(),
                Color = EsColorValido(color) ? color : "#64748B"
            };

            tablero.Columnas.Add(columna);
            ActualizarTablero();
            GuardarTareas();
        }

        private void EditarColumna(ColumnaDatos columna)
        {
            MostrarDialogoColumna(columna);
        }

        private void MostrarDialogoColumna(ColumnaDatos? columna)
        {
            bool esNueva = columna == null;

            Window ventana = CrearVentana(
                esNueva ? "Nueva columna" : "Editar columna", 390, 330);

            StackPanel contenido = CrearContenidoDialogo(ventana);
            contenido.Children.Add(CrearEtiqueta("Nombre de la columna"));

            TextBox txtNombre = new TextBox
            {
                Text = columna?.Nombre ?? "",
                Height = 38,
                Padding = new Thickness(10),
                FontSize = 13,
                Margin = new Thickness(0, 5, 0, 18)
            };

            contenido.Children.Add(txtNombre);
            contenido.Children.Add(CrearEtiqueta("Color de la columna"));

            ComboBox cmbColor = new ComboBox
            {
                Height = 38,
                FontSize = 13,
                Margin = new Thickness(0, 5, 0, 20)
            };

            for (int i = 0; i < colores.Length; i++)
            {
                ComboBoxItem item = new ComboBoxItem
                {
                    Content = NombreColor(i),
                    Tag = colores[i]
                };

                cmbColor.Items.Add(item);

                if (esNueva && i == 1)
                    cmbColor.SelectedIndex = i;

                if (columna != null &&
                    string.Equals(
                        colores[i],
                        columna.Color,
                        StringComparison.OrdinalIgnoreCase))
                {
                    cmbColor.SelectedIndex = i;
                }
            }

            if (cmbColor.SelectedIndex < 0)
                cmbColor.SelectedIndex = 0;

            contenido.Children.Add(cmbColor);

            Button btnGuardar = CrearBoton(
                esNueva ? "Crear columna" : "Guardar cambios");

            btnGuardar.Click += (s, e) =>
            {
                string nombre = txtNombre.Text.Trim();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    MessageBox.Show(
                        "Introduce un nombre para la columna.",
                        "Campo obligatorio",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (cmbColor.SelectedItem is not ComboBoxItem seleccionado ||
                    seleccionado.Tag is not string color)
                {
                    return;
                }

                if (columna == null)
                {
                    CrearColumna(nombre, color);
                }
                else
                {
                    columna.Nombre = nombre;
                    columna.Color = color;

                    ActualizarTablero();
                    GuardarTareas();
                }

                ventana.DialogResult = true;
                ventana.Close();
            };

            contenido.Children.Add(btnGuardar);
            ventana.ShowDialog();
        }

        // ELIMINAR COLUMNAS

        private void EliminarColumna(ColumnaDatos columna)
        {
            if (tablero.Columnas.Count <= 1)
            {
                MessageBox.Show(
                    "El tablero debe tener al menos una columna.",
                    "No se puede eliminar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult resultado = MessageBox.Show(
                "¿Qué quieres hacer con las tareas de esta columna?\n\n" +
                "Sí: moverlas a otra columna.\n" +
                "No: eliminar también sus tareas.\n" +
                "Cancelar: no hacer nada.",
                "Eliminar columna",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Cancel)
                return;

            if (resultado == MessageBoxResult.Yes)
            {
                ColumnaDatos? destino =
                    tablero.Columnas.FirstOrDefault(c => c.Id != columna.Id);

                if (destino == null)
                    return;

                foreach (TareaDatos tarea in columna.Tareas)
                {
                    tarea.ColumnaId = destino.Id;
                    destino.Tareas.Add(tarea);
                }
            }

            tablero.Columnas.Remove(columna);

            ActualizarTablero();
            GuardarTareas();
        }

        // CREAR Y EDITAR TAREAS

        private void NuevaTarea(ColumnaDatos columna)
        {
            MostrarDialogoTarea(columna, null);
        }

        private void EditarTarea(ColumnaDatos columna, TareaDatos tarea)
        {
            MostrarDialogoTarea(columna, tarea);
        }

        private void MostrarDialogoTarea(
            ColumnaDatos columna,
            TareaDatos? tarea)
        {
            bool esNueva = tarea == null;

            Window ventana = CrearVentana(
                esNueva ? "Nueva tarea" : "Editar tarea", 450, 570);

            StackPanel contenido = CrearContenidoDialogo(ventana);

            // TÍTULO
            contenido.Children.Add(CrearEtiqueta("Título"));

            TextBox txtTitulo = new TextBox
            {
                Text = tarea?.Titulo ?? "",
                Height = 40,
                Padding = new Thickness(10),
                Margin = new Thickness(0, 5, 0, 18)
            };

            contenido.Children.Add(txtTitulo);

            // DESCRIPCIÓN
            contenido.Children.Add(CrearEtiqueta("Descripción"));

            TextBox txtDescripcion = new TextBox
            {
                Text = tarea?.Descripcion ?? "",
                Height = 100,
                Padding = new Thickness(10),
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Margin = new Thickness(0, 5, 0, 18)
            };

            contenido.Children.Add(txtDescripcion);

            // CALENDARIO
            contenido.Children.Add(
                CrearEtiqueta("Fecha de vencimiento (opcional)"));

            DatePicker selectorFecha = new DatePicker
            {
                SelectedDate = tarea?.FechaVencimiento,
                SelectedDateFormat = DatePickerFormat.Short,
                Height = 36,
                FontSize = 13,
                Margin = new Thickness(0, 5, 0, 5)
            };

            contenido.Children.Add(selectorFecha);

            // BOTÓN PARA QUITAR LA FECHA
            Button btnQuitarFecha =
                CrearBotonSecundario("Quitar fecha");

            btnQuitarFecha.Margin =
                new Thickness(0, 0, 0, 18);

            btnQuitarFecha.Click += (s, e) =>
            {
                selectorFecha.SelectedDate = null;
            };

            contenido.Children.Add(btnQuitarFecha);

            // GUARDAR TAREA
            Button btnGuardar = CrearBoton(
                esNueva ? "Crear tarea" : "Guardar cambios");

            btnGuardar.Click += (s, e) =>
            {
                string titulo = txtTitulo.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();

                if (string.IsNullOrWhiteSpace(titulo))
                {
                    MessageBox.Show(
                        "Introduce un título para la tarea.",
                        "Campo obligatorio",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                if (tarea == null)
                {
                    TareaDatos nueva = new TareaDatos
                    {
                        Id = Guid.NewGuid().ToString(),
                        Titulo = titulo,
                        Descripcion = descripcion,
                        ColumnaId = columna.Id,
                        FechaVencimiento = selectorFecha.SelectedDate?.Date
                    };

                    columna.Tareas.Add(nueva);
                }
                else
                {
                    tarea.Titulo = titulo;
                    tarea.Descripcion = descripcion;
                    tarea.FechaVencimiento =
                        selectorFecha.SelectedDate?.Date;
                }

                ActualizarTablero();
                GuardarTareas();

                ventana.DialogResult = true;
                ventana.Close();
            };

            contenido.Children.Add(btnGuardar);
            ventana.ShowDialog();
        }

        // ELIMINAR TAREAS

        private void EliminarTarea(
            ColumnaDatos columna,
            TareaDatos tarea)
        {
            MessageBoxResult resultado = MessageBox.Show(
                "¿Quieres eliminar la tarea \"" + tarea.Titulo + "\"?",
                "Eliminar tarea",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado != MessageBoxResult.Yes)
                return;

            columna.Tareas.Remove(tarea);

            ActualizarTablero();
            GuardarTareas();
        }

        // CONSTRUIR EL TABLERO

        private void ActualizarTablero()
        {
            PanelColumnas.Children.Clear();

            foreach (ColumnaDatos columna in tablero.Columnas)
            {
                Border contenedor = new Border
                {
                    Width = 285,
                    Margin = new Thickness(0, 0, 15, 0),
                    Padding = new Thickness(13),
                    Background = new SolidColorBrush(
                        Color.FromRgb(30, 41, 59)),
                    BorderBrush = new SolidColorBrush(
                        Color.FromRgb(51, 65, 85)),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(12),
                    AllowDrop = true,
                    Tag = columna
                };

                StackPanel contenido = new StackPanel();

                // CABECERA DE LA COLUMNA
                Grid cabecera = new Grid
                {
                    Margin = new Thickness(0, 0, 0, 14)
                };

                cabecera.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width = new GridLength(1, GridUnitType.Star)
                    });

                cabecera.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width = GridLength.Auto
                    });

                StackPanel tituloPanel = new StackPanel();

                StackPanel tituloLinea = new StackPanel
                {
                    Orientation = Orientation.Horizontal
                };

                Border indicador = new Border
                {
                    Width = 9,
                    Height = 9,
                    CornerRadius = new CornerRadius(5),
                    Background = CrearColor(columna.Color),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 8, 0)
                };

                tituloLinea.Children.Add(indicador);

                TextBlock txtNombre = new TextBlock
                {
                    Text = columna.Nombre,
                    FontSize = 15,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    TextWrapping = TextWrapping.Wrap,
                    VerticalAlignment = VerticalAlignment.Center
                };

                tituloLinea.Children.Add(txtNombre);
                tituloPanel.Children.Add(tituloLinea);

                TextBlock contador = new TextBlock
                {
                    Text = columna.Tareas.Count + " tareas",
                    FontSize = 11,
                    Foreground = new SolidColorBrush(
                        Color.FromRgb(148, 163, 184)),
                    Margin = new Thickness(17, 5, 0, 0)
                };

                tituloPanel.Children.Add(contador);
                cabecera.Children.Add(tituloPanel);

                // BOTONES DE LA COLUMNA
                StackPanel botones = new StackPanel
                {
                    Orientation = Orientation.Horizontal
                };

                Button btnEditar = CrearBotonPequeno("✎");
                btnEditar.ToolTip = "Editar columna";
                btnEditar.Click += (s, e) => EditarColumna(columna);

                Button btnEliminar = CrearBotonPequeno("×");
                btnEliminar.ToolTip = "Eliminar columna";
                btnEliminar.Click += (s, e) => EliminarColumna(columna);

                botones.Children.Add(btnEditar);
                botones.Children.Add(btnEliminar);

                Grid.SetColumn(botones, 1);
                cabecera.Children.Add(botones);

                contenido.Children.Add(cabecera);

                // TARJETAS DE TAREAS
                StackPanel panelTarjetas = new StackPanel
                {
                    AllowDrop = true,
                    Tag = columna
                };

                foreach (TareaDatos tarea in columna.Tareas)
                {
                    TarjetaTarea tarjeta = new TarjetaTarea
                    {
                        Id = tarea.Id,
                        ColumnaId = columna.Id,
                        Titulo = tarea.Titulo,
                        Descripcion = tarea.Descripcion,
                        FechaVencimiento = tarea.FechaVencimiento
                    };

                    tarjeta.EditarSolicitado +=
                        (s, e) => EditarTarea(columna, tarea);

                    tarjeta.EliminarSolicitado +=
                        (s, e) => EliminarTarea(columna, tarea);

                    panelTarjetas.Children.Add(tarjeta);
                }

                contenido.Children.Add(panelTarjetas);

                // BOTÓN AÑADIR TAREA
                Button btnNuevaTarea =
                    CrearBotonSecundario("+ Añadir tarea");

                btnNuevaTarea.Margin =
                    new Thickness(0, 5, 0, 0);

                btnNuevaTarea.Click +=
                    (s, e) => NuevaTarea(columna);

                contenido.Children.Add(btnNuevaTarea);

                contenedor.Child = contenido;

                // EVENTOS DE ARRASTRAR Y SOLTAR
                contenedor.DragEnter += Columna_DragEnter;
                contenedor.DragOver += Columna_DragOver;
                contenedor.DragLeave += Columna_DragLeave;
                contenedor.Drop += Columna_Drop;

                panelTarjetas.DragEnter += Columna_DragEnter;
                panelTarjetas.DragOver += Columna_DragOver;
                panelTarjetas.Drop += Columna_Drop;

                PanelColumnas.Children.Add(contenedor);
            }
        }

        // ARRASTRAR TAREAS ENTRE COLUMNAS

        private void Columna_DragEnter(
            object sender,
            DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(TarjetaTarea)))
            {
                e.Effects = DragDropEffects.Move;

                if (sender is Border borde)
                {
                    borde.BorderBrush = Brushes.DodgerBlue;
                    borde.BorderThickness = new Thickness(2);
                }
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }

            e.Handled = true;
        }

        private void Columna_DragOver(
            object sender,
            DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(TarjetaTarea))
                ? DragDropEffects.Move
                : DragDropEffects.None;

            e.Handled = true;
        }

        private void Columna_DragLeave(
            object sender,
            DragEventArgs e)
        {
            if (sender is Border borde)
            {
                borde.BorderBrush =
                    new SolidColorBrush(Color.FromRgb(51, 65, 85));

                borde.BorderThickness = new Thickness(1);
            }
        }

        private void Columna_Drop(
            object sender,
            DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TarjetaTarea)))
                return;

            if (e.Data.GetData(typeof(TarjetaTarea))
                is not TarjetaTarea tarjeta)
            {
                return;
            }

            if (sender is not FrameworkElement elemento ||
                elemento.Tag is not ColumnaDatos destino)
            {
                return;
            }

            ColumnaDatos? origen =
                tablero.Columnas.FirstOrDefault(
                    c => c.Id == tarjeta.ColumnaId);

            if (origen == null || origen.Id == destino.Id)
                return;

            TareaDatos? tarea =
                origen.Tareas.FirstOrDefault(
                    t => t.Id == tarjeta.Id);

            if (tarea == null)
                return;

            origen.Tareas.Remove(tarea);

            tarea.ColumnaId = destino.Id;
            destino.Tareas.Add(tarea);

            ActualizarTablero();
            GuardarTareas();

            e.Handled = true;
        }

        // GUARDAR Y CARGAR JSON

        public void GuardarTareas()
        {
            try
            {
                Directory.CreateDirectory(carpetaDatos);

                JsonSerializerOptions opciones =
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    };

                string json =
                    JsonSerializer.Serialize(tablero, opciones);

                File.WriteAllText(RutaArchivo, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el tablero.\n\n" + ex.Message,
                    "Error al guardar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        public void CargarTareas()
        {
            try
            {
                if (File.Exists(RutaArchivo))
                {
                    string json = File.ReadAllText(RutaArchivo);

                    TableroDatos? datos =
                        JsonSerializer.Deserialize<TableroDatos>(json);

                    if (datos != null)
                        tablero = datos;
                }

                tablero.Columnas ??= new List<ColumnaDatos>();

                foreach (ColumnaDatos columna in tablero.Columnas)
                {
                    if (columna == null)
                        continue;

                    if (string.IsNullOrWhiteSpace(columna.Id))
                        columna.Id = Guid.NewGuid().ToString();

                    columna.Nombre ??= "Nueva columna";
                    columna.Tareas ??= new List<TareaDatos>();

                    if (!EsColorValido(columna.Color))
                        columna.Color = "#64748B";

                    foreach (TareaDatos tarea in columna.Tareas)
                    {
                        if (tarea == null)
                            continue;

                        if (string.IsNullOrWhiteSpace(tarea.Id))
                            tarea.Id = Guid.NewGuid().ToString();

                        tarea.Titulo ??= "Sin título";
                        tarea.Descripcion ??= "";
                        tarea.ColumnaId = columna.Id;
                    }
                }

                tablero.Columnas.RemoveAll(c => c == null);

                if (tablero.Columnas.Count == 0)
                {
                    CrearColumnasIniciales();
                    GuardarTareas();
                }

                ActualizarTablero();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo cargar el tablero. Se creará uno nuevo.\n\n" +
                    ex.Message,
                    "Error al cargar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                tablero = new TableroDatos();

                CrearColumnasIniciales();
                ActualizarTablero();
                GuardarTareas();
            }
        }

        private void CrearColumnasIniciales()
        {
            tablero.Columnas = new List<ColumnaDatos>
            {
                new ColumnaDatos
                {
                    Id = Guid.NewGuid().ToString(),
                    Nombre = "Pendiente",
                    Color = "#D97706"
                },
                new ColumnaDatos
                {
                    Id = Guid.NewGuid().ToString(),
                    Nombre = "En proceso",
                    Color = "#2563EB"
                },
                new ColumnaDatos
                {
                    Id = Guid.NewGuid().ToString(),
                    Nombre = "Hecho",
                    Color = "#059669"
                }
            };
        }

        // MÉTODOS AUXILIARES DE INTERFAZ

        private Window CrearVentana(
            string titulo,
            double ancho,
            double alto)
        {
            return new Window
            {
                Title = titulo,
                Width = ancho,
                Height = alto,
                WindowStartupLocation =
                    WindowStartupLocation.CenterOwner,
                Owner = Window.GetWindow(this),
                ResizeMode = ResizeMode.NoResize,
                Background = new SolidColorBrush(
                    Color.FromRgb(30, 41, 59)),
                Foreground = Brushes.White
            };
        }

        private StackPanel CrearContenidoDialogo(Window ventana)
        {
            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(22)
            };

            ScrollViewer scroll = new ScrollViewer
            {
                Content = panel,
                VerticalScrollBarVisibility =
                    ScrollBarVisibility.Auto
            };

            ventana.Content = scroll;

            return panel;
        }

        private TextBlock CrearEtiqueta(string texto)
        {
            return new TextBlock
            {
                Text = texto,
                Foreground = Brushes.White,
                FontWeight = FontWeights.SemiBold,
                FontSize = 13
            };
        }

        private Button CrearBoton(string texto)
        {
            return new Button
            {
                Content = texto,
                Height = 40,
                Background = new SolidColorBrush(
                    Color.FromRgb(37, 99, 235)),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private Button CrearBotonPequeno(string texto)
        {
            return new Button
            {
                Content = texto,
                Width = 27,
                Height = 27,
                Margin = new Thickness(3, 0, 0, 0),
                Background = new SolidColorBrush(
                    Color.FromRgb(51, 65, 85)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private Button CrearBotonSecundario(string texto)
        {
            return new Button
            {
                Content = texto,
                Height = 36,
                HorizontalContentAlignment =
                    HorizontalAlignment.Left,
                Padding = new Thickness(10, 0, 0, 0),
                Background = new SolidColorBrush(
                    Color.FromRgb(51, 65, 85)),
                Foreground = new SolidColorBrush(
                    Color.FromRgb(203, 213, 225)),
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private string NombreColor(int indice)
        {
            return indice switch
            {
                0 => "Gris",
                1 => "Azul",
                2 => "Morado",
                3 => "Verde",
                4 => "Naranja",
                5 => "Rojo",
                6 => "Rosa",
                7 => "Turquesa",
                _ => "Color"
            };
        }

        private SolidColorBrush CrearColor(string? codigo)
        {
            if (!EsColorValido(codigo))
            {
                return new SolidColorBrush(
                    Color.FromRgb(100, 116, 139));
            }

            object? valor =
                ColorConverter.ConvertFromString(codigo!);

            return new SolidColorBrush(
                valor is Color color
                    ? color
                    : Color.FromRgb(100, 116, 139));
        }

        private bool EsColorValido(string? codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return false;

            try
            {
                return ColorConverter.ConvertFromString(codigo) is Color;
            }
            catch
            {
                return false;
            }
        }
    }
}