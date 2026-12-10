using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HotelBrisasdelEste
{
    public partial class frmReservas : Form
    {
        private int contadorReservas = 0;
        private decimal acumuladorIngresos = 0m;
        private readonly CultureInfo rdCulture = new CultureInfo("es-DO");

        public frmReservas()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            this.Text = "Hotel Brisas del Este - Reservas (frmReservas)";

            cboTipo.Items.Clear();
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.SelectedIndex = -1;

            ActualizarResumenTotales();
            LimpiarResultadosReserva();
        }

        private bool ValidarCampos(out string huesped, out string telefonoLimpio, out int habitacion, out string tipo, out int noches)
        {
            errorProvider1.Clear();
            bool esValido = true;

            huesped = txtHuesped.Text.Trim();
            telefonoLimpio = new string(txtTelefono.Text.Where(char.IsDigit).ToArray());
            tipo = cboTipo.SelectedIndex >= 0 ? cboTipo.SelectedItem.ToString() : string.Empty;
            habitacion = 0;
            noches = 0;

            if (string.IsNullOrWhiteSpace(huesped) || !Regex.IsMatch(huesped, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]+$"))
            {
                errorProvider1.SetError(txtHuesped, "Ingrese un nombre válido (solo letras y espacios).");
                esValido = false;
            }

            string telRaw = txtTelefono.Text.Trim();
            bool soloDigitosYGuiones = !string.IsNullOrEmpty(telRaw) && Regex.IsMatch(telRaw, @"^[0-9\-]+$");
            if (!soloDigitosYGuiones || telefonoLimpio.Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos (se permiten guiones).");
                esValido = false;
            }

            if (!int.TryParse(txtHabitacion.Text.Trim(), out habitacion) || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe ser un número entre 101 y 120.");
                esValido = false;
            }

            if (cboTipo.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo de habitación.");
                esValido = false;
            }

            if (!int.TryParse(txtNoches.Text.Trim(), out noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30.");
                esValido = false;
            }

            return esValido;
        }

        private decimal ObtenerTarifaPorTipo(string tipo)
        {
            switch (tipo)
            {
                case "Sencilla":
                    return 2000m;
                case "Doble":
                    return 3200m;
                case "Suite":
                    return 5500m;
                default:
                    return 0m;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out string huesped, out string telefonoLimpio, out int habitacion, out string tipo, out int noches))
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los indicadores de error.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            if (noches > 15)
            {
                DialogResult confirmGerencia = MessageBox.Show(
                    "Estadía de más de 15 noches, requiere confirmación de gerencia. ¿Desea continuar con el registro?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmGerencia != DialogResult.Yes)
                {
                    return;
                }
            }

            decimal tarifa = ObtenerTarifaPorTipo(tipo);
            decimal importe = tarifa * noches;

            if (noches >= 5)
            {
                importe *= 0.90m;
            }

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            lblImporte.Text = $"RD$ {importe.ToString("N2", rdCulture)}";
            lblItbis.Text = $"RD$ {itbis.ToString("N2", rdCulture)}";
            lblTotal.Text = $"RD$ {total.ToString("N2", rdCulture)}";

            contadorReservas++;
            acumuladorIngresos += total;
            ActualizarResumenTotales();

            btnRegistrar.Enabled = false;

            MessageBox.Show(
                $"Reserva registrada.\nHabitación: {habitacion}\nTotal: RD$ {total.ToString("N2", rdCulture)}",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;

            LimpiarResultadosReserva();
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea confirmar la reserva y salir?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void LimpiarResultadosReserva()
        {
            lblImporte.Text = "RD$ 0.00";
            lblItbis.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";
        }

        private void ActualizarResumenTotales()
        {
            lblContador.Text = $"Reservas: {contadorReservas}";
            lblIngresos.Text = $"Ingresos: RD$ {acumuladorIngresos.ToString("N2", rdCulture)}";
        }
    }
}