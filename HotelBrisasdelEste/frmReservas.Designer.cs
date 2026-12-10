using System.Drawing;
using System.Windows.Forms;

namespace HotelBrisasdelEste
{
    partial class frmReservas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private TextBox txtHuesped;
        private TextBox txtTelefono;
        private TextBox txtHabitacion;
        private ComboBox cboTipo;
        private TextBox txtNoches;
        private Label lblImporte;
        private Label lblItbis;
        private Label lblTotal;
        private Label lblContador;
        private Label lblIngresos;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.txtHuesped = new TextBox();
            this.txtTelefono = new TextBox();
            this.txtHabitacion = new TextBox();
            this.cboTipo = new ComboBox();
            this.txtNoches = new TextBox();
            this.lblImporte = new Label();
            this.lblItbis = new Label();
            this.lblTotal = new Label();
            this.lblContador = new Label();
            this.lblIngresos = new Label();
            this.btnRegistrar = new Button();
            this.btnNuevaReserva = new Button();
            this.btnSalir = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            Label[] etiquetas =
            {
                CrearEtiqueta("Huésped:", 25, 25),
                CrearEtiqueta("Teléfono:", 25, 65),
                CrearEtiqueta("Habitación (101-120):", 25, 105),
                CrearEtiqueta("Tipo de habitación:", 25, 145),
                CrearEtiqueta("Noches (1-30):", 25, 185),
                CrearEtiqueta("Importe:", 25, 240),
                CrearEtiqueta("ITBIS (18%):", 25, 270),
                CrearEtiqueta("Total:", 25, 300),
                CrearEtiqueta("Contador reservas:", 280, 240),
                CrearEtiqueta("Ingresos acumulados:", 280, 270)
            };
            this.Controls.AddRange(etiquetas);

            this.txtHuesped.Location = new Point(170, 22);
            this.txtHuesped.Size = new Size(200, 23);

            this.txtTelefono.Location = new Point(170, 62);
            this.txtTelefono.Size = new Size(200, 23);

            this.txtHabitacion.Location = new Point(170, 102);
            this.txtHabitacion.Size = new Size(100, 23);

            this.cboTipo.Location = new Point(170, 142);
            this.cboTipo.Size = new Size(200, 23);

            this.txtNoches.Location = new Point(170, 182);
            this.txtNoches.Size = new Size(100, 23);

            this.lblImporte.Location = new Point(120, 240);
            this.lblImporte.AutoSize = true;

            this.lblItbis.Location = new Point(120, 270);
            this.lblItbis.AutoSize = true;

            this.lblTotal.Location = new Point(120, 300);
            this.lblTotal.AutoSize = true;

            this.lblContador.Location = new Point(440, 240);
            this.lblContador.AutoSize = true;

            this.lblIngresos.Location = new Point(440, 270);
            this.lblIngresos.AutoSize = true;

            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Location = new Point(25, 350);
            this.btnRegistrar.Size = new Size(120, 35);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.btnNuevaReserva.Text = "Nueva Reserva";
            this.btnNuevaReserva.Location = new Point(160, 350);
            this.btnNuevaReserva.Size = new Size(130, 35);
            this.btnNuevaReserva.Click += new System.EventHandler(this.btnNuevaReserva_Click);

            this.btnSalir.Text = "Salir";
            this.btnSalir.Location = new Point(305, 350);
            this.btnSalir.Size = new Size(100, 35);
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            this.errorProvider1.ContainerControl = this;

            this.ClientSize = new Size(580, 410);
            this.Controls.AddRange(new Control[]
            {
                txtHuesped, txtTelefono, txtHabitacion, cboTipo, txtNoches,
                lblImporte, lblItbis, lblTotal, lblContador, lblIngresos,
                btnRegistrar, btnNuevaReserva, btnSalir
            });

            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label CrearEtiqueta(string texto, int x, int y)
        {
            return new Label
            {
                Text = texto,
                Location = new Point(x, y),
                AutoSize = true
            };
        }
    }
}