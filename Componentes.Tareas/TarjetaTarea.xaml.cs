using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Componentes.Tareas
{
    public partial class TarjetaTarea : UserControl
    {
        private Point posicionInicial;
        private bool estaAmpliada;
        private bool seHaArrastrado;

        public string Id { get; set; } = "";
        public string ColumnaId { get; set; } = "";

        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(
                nameof(Titulo), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata("Sin título"));

        [Category("Datos")]
        [Description("Título de la tarea")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        public static readonly DependencyProperty DescripcionProperty =
            DependencyProperty.Register(
                nameof(Descripcion), typeof(string), typeof(TarjetaTarea),
                new PropertyMetadata("Sin descripción"));

        [Category("Datos")]
        [Description("Descripción de la tarea")]
        public string Descripcion
        {
            get => (string)GetValue(DescripcionProperty);
            set => SetValue(DescripcionProperty, value);
        }

        public static readonly DependencyProperty FechaVencimientoProperty =
            DependencyProperty.Register(
                nameof(FechaVencimiento),
                typeof(DateTime?),
                typeof(TarjetaTarea),
                new PropertyMetadata(null, FechaVencimiento_Cambiada));

        [Category("Datos")]
        [Description("Fecha de vencimiento de la tarea")]
        public DateTime? FechaVencimiento
        {
            get => (DateTime?)GetValue(FechaVencimientoProperty);
            set => SetValue(FechaVencimientoProperty, value);
        }

        public static readonly RoutedEvent EditarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(
                nameof(EditarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        public event RoutedEventHandler EditarSolicitado
        {
            add => AddHandler(EditarSolicitadoEvent, value);
            remove => RemoveHandler(EditarSolicitadoEvent, value);
        }

        public static readonly RoutedEvent EliminarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(
                nameof(EliminarSolicitado), RoutingStrategy.Bubble,
                typeof(RoutedEventHandler), typeof(TarjetaTarea));

        public event RoutedEventHandler EliminarSolicitado
        {
            add => AddHandler(EliminarSolicitadoEvent, value);
            remove => RemoveHandler(EliminarSolicitadoEvent, value);
        }

        public TarjetaTarea()
        {
            InitializeComponent();
            ActualizarFecha();
        }

        private static void FechaVencimiento_Cambiada(
            DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TarjetaTarea tarjeta && tarjeta.IsInitialized)
                tarjeta.ActualizarFecha();
        }

        private void ActualizarFecha()
        {
            if (PanelFecha == null || FechaTexto == null)
                return;

            if (!FechaVencimiento.HasValue)
            {
                PanelFecha.Visibility = Visibility.Collapsed;
                return;
            }

            DateTime fecha = FechaVencimiento.Value.Date;
            DateTime hoy = DateTime.Today;

            if (fecha < hoy)
            {
                FechaTexto.Text = "Vencida · " + fecha.ToString("dd/MM/yyyy");
                FechaTexto.Foreground =
                    new SolidColorBrush(Color.FromRgb(254, 202, 202));
                PanelFecha.Background =
                    new SolidColorBrush(Color.FromRgb(127, 29, 29));
            }
            else if (fecha == hoy)
            {
                FechaTexto.Text = "Vence hoy · " + fecha.ToString("dd/MM/yyyy");
                FechaTexto.Foreground =
                    new SolidColorBrush(Color.FromRgb(254, 215, 170));
                PanelFecha.Background =
                    new SolidColorBrush(Color.FromRgb(124, 45, 18));
            }
            else if (fecha <= hoy.AddDays(3))
            {
                FechaTexto.Text = "Vence pronto · " + fecha.ToString("dd/MM/yyyy");
                FechaTexto.Foreground =
                    new SolidColorBrush(Color.FromRgb(191, 219, 254));
                PanelFecha.Background =
                    new SolidColorBrush(Color.FromRgb(30, 64, 115));
            }
            else
            {
                FechaTexto.Text = "Vencimiento · " + fecha.ToString("dd/MM/yyyy");
                FechaTexto.Foreground =
                    new SolidColorBrush(Color.FromRgb(187, 247, 208));
                PanelFecha.Background =
                    new SolidColorBrush(Color.FromRgb(20, 83, 45));
            }

            PanelFecha.Visibility = Visibility.Visible;
        }

        private void AlternarAmpliacion()
        {
            estaAmpliada = !estaAmpliada;

            if (estaAmpliada)
            {
                TextoDescripcion.Visibility = Visibility.Collapsed;
                PanelDetalles.Visibility = Visibility.Visible;

                BordeTarjeta.BorderBrush =
                    new SolidColorBrush(Color.FromRgb(59, 130, 246));
                BordeTarjeta.Background =
                    new SolidColorBrush(Color.FromRgb(30, 45, 67));
            }
            else
            {
                TextoDescripcion.Visibility = Visibility.Visible;
                PanelDetalles.Visibility = Visibility.Collapsed;

                BordeTarjeta.BorderBrush =
                    new SolidColorBrush(Color.FromRgb(48, 66, 93));
                BordeTarjeta.Background =
                    new SolidColorBrush(Color.FromRgb(29, 43, 64));
            }
        }

        protected virtual void OnEditarSolicitado()
        {
            RaiseEvent(new RoutedEventArgs(EditarSolicitadoEvent, this));
        }

        protected virtual void OnEliminarSolicitado()
        {
            RaiseEvent(new RoutedEventArgs(EliminarSolicitadoEvent, this));
        }

        private void Editar_Click(object sender, RoutedEventArgs e)
        {
            OnEditarSolicitado();
        }

        private void Eliminar_Click(object sender, RoutedEventArgs e)
        {
            OnEliminarSolicitado();
        }

        private void Tarjeta_MouseDown(object sender, MouseButtonEventArgs e)
        {
            posicionInicial = e.GetPosition(null);
            seHaArrastrado = false;
        }

        private void Tarjeta_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed)
                return;

            if (EsBoton(e.OriginalSource as DependencyObject))
                return;

            Point posicionActual = e.GetPosition(null);

            double diferenciaX =
                Math.Abs(posicionActual.X - posicionInicial.X);

            double diferenciaY =
                Math.Abs(posicionActual.Y - posicionInicial.Y);

            if (diferenciaX < SystemParameters.MinimumHorizontalDragDistance &&
                diferenciaY < SystemParameters.MinimumVerticalDragDistance)
                return;

            seHaArrastrado = true;

            DataObject datos = new DataObject(typeof(TarjetaTarea), this);

            DragDrop.DoDragDrop(
                this,
                datos,
                DragDropEffects.Move);
        }

        private void Tarjeta_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (seHaArrastrado)
                return;

            if (EsBoton(e.OriginalSource as DependencyObject))
                return;

            AlternarAmpliacion();
        }

        private bool EsBoton(DependencyObject? elemento)
        {
            while (elemento != null)
            {
                if (elemento is Button)
                    return true;

                if (elemento is Visual ||
                    elemento is System.Windows.Media.Media3D.Visual3D)
                {
                    elemento = VisualTreeHelper.GetParent(elemento);
                }
                else if (elemento is FrameworkContentElement contenido)
                {
                    elemento = contenido.Parent;
                }
                else
                {
                    break;
                }
            }

            return false;
        }
    }
}