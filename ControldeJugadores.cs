using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto_Casino
{
    /*
   * =========================================================================
   * CONTROL DE JUGADORES - PROYECTO CASINO (EDICIÓN MIGAJERA & BALADAS)
   * =========================================================================
   * HIMNO PRINCIPAL:
   * ★ "Lo que soy" - Los Vaguens
   *   ("Yo soy solamente lo que soy, ni más, ni menos, solo eso soy...
   *     Y soy solamente un perdedor, pronto seré un ganador")
   * 
   * ESPECIAL MON LAFERTE - SELECCIÓN MIGAJERA OFICIAL:
   * 💔 Tu Falta de Querer ("Ven y cuéntame la verdad, ten piedad...")
   * 💔 Mi Buen Amor ("¿Cómo se supone que te deje ir?...")
   * 💔 Si Tú Me Quisieras ("Si tú me quisieras un poquito nada más...")
   * 💔 Amor Completo ("Te amo y más de lo que puedes imaginar...")
   * 💔 Antes de Ti ("Antes de ti no había nada...")
   * 💔 Tormento ("Me vuelvo loca si no estás...")
   * 💔 Pa' Dónde Se Fue ("¿Pa' dónde se fue el amor que me jurabas?...")
   * 💔 Vuelve Por Favor ("Vuelve por favor, que me muero de dolor...")
   * 💔 Orgasmo Para Dos | Flaco | Cristal | La Trenza | El Cristal
   * 💔 Se Me Va a Quemar el Corazón | Funeral | Algo Es Mejor | Química Mayor
   * 
   * LOS VAGUENS:
   * - Lo que soy | Labios Carmín | California | Penurias | Cómplices
   * - Al Despertar | El Olvido | ¿Quién Ganó? | Nuestro Último Adiós | Vuelve
   * 
   * CLÁSICOS Y VIBRAS:
   * - Rocío Dúrcal: La gata bajo la lluvia
   * - The Weeknd: Blinding Lights, Starboy, Save Your Tears, After Hours, Die For You, The Hills
   * - Kenny G: Songbird, Forever in Love, Silhouette, Havana, Going Home
   * - Kali Uchis: Telepatía, Moonlight, After The Storm, Igual Que Un Ángel, Loner
   * 
   * ÁLBUM COMPLETO: DATA - Tainy (20 Tracks):
   * 01. Obstáculo | 02. PASIEMPRE | 03. Todavía | 04. FANTASMA | AVC
   * 05. MOJABI GHOST | 06. 11 Y ONCE | 07. desde las 10 (KANY'S INTERLUDE)
   * 08. mañana | 09. BUENOS AIRES | 10. COLMILLO | 11. LA BABY | 12. me jodi...
   * 13. VOLVER | 14. EN VISTO | 15. Lo Siento BB:/ | 16. si preguntas por mi
   * 17. Sci-Fi | 18. CORLEONE INTERLUDE | 19. PARANORMAL | 20. SACRIFICIO
   * 
   * ÁLBUM COMPLETO: DeBÍ TiRAR MáS FOToS (DtMF) - Bad Bunny (17 Tracks):
   * 01. NUEVAYoL | 02. VOY A LLeVARTE PA PR | 03. BAILE INoLVIDABLE
   * 04. PERFuMITO NUEVO | 05. WELTiTA | 06. VeLDÁ | 07. EL CLúB
   * 08. KETU TeCRÉ | 09. BOKeTE | 10. KLOuFRENS | 11. TURiSTA
   * 12. CAFé CON RON | 13. PIToRRO DE COCO | 14. LO QUE LE PASÓ A HAWAii
   * 15. EoO | 16. DtMF | 17. LA MuDANZA
   * =========================================================================
   */
    public partial class ControldeJugadores : Form
    {
        private readonly string _connectionString = @"Server=DESKTOP-GDAOJOT\SQLEXPRESS;Database=DB_AZAR_USAM;Trusted_Connection=True;Encrypt=False;";
        private int _idJugadorSeleccionado = 0;

        public ControldeJugadores()
        {
            InitializeComponent();
        }

        private void ControldeJugadores_Load(object sender, EventArgs e)
        {
            RefrescarCatalogo();
        }

        private void RefrescarCatalogo()
        {
            try
            {
                dgvJugadores.DataSource = ObtenerListadoJugadores();
                ConfigurarEstilosTabla();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al actualizar el listado: {ex.Message}");
            }
        }

        private void ConfigurarEstilosTabla()
        {
            if (dgvJugadores.DataSource == null) return;

            dgvJugadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJugadores.EnableHeadersVisualStyles = false;
            dgvJugadores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 34, 64);
            dgvJugadores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvJugadores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvJugadores.DefaultCellStyle.BackColor = Color.FromArgb(23, 42, 69);
            dgvJugadores.DefaultCellStyle.ForeColor = Color.White;

            if (dgvJugadores.Columns["ID"] != null) dgvJugadores.Columns["ID"].Width = 60;
        }

        // ========================================================
        // AQUÍ ESTÁ EL MÉTODO QUE BUSCABA EL DISEÑADOR VISUAL
        // ========================================================
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Método vacío para solucionar el error del diseñador residual
        }

        private void dgvJugadores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow fila = dgvJugadores.Rows[e.RowIndex];
                _idJugadorSeleccionado = Convert.ToInt32(fila.Cells["ID"].Value);
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtCarnet.Text = fila.Cells["Carnet"].Value.ToString();
                txtSaldo.Text = fila.Cells["Saldo"].Value.ToString();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al seleccionar el registro: {ex.Message}");
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCamposFormulario(out string mensajeError))
            {
                MostrarAdvertencia(mensajeError);
                return;
            }

            var nuevoJugador = MapearCamposAEntidad();

            try
            {
                EjecutarComandoInsert(nuevoJugador);
                MostrarInformacion("Jugador registrado exitosamente.");
                LimpiarFormulario();
                RefrescarCatalogo();
            }
            catch (Exception ex)
            {
                MostrarError($"No se pudo completar el registro: {ex.Message}");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (_idJugadorSeleccionado == 0)
            {
                MostrarAdvertencia("Seleccione un jugador del listado para modificar sus datos.");
                return;
            }

            if (!ValidarCamposFormulario(out string mensajeError))
            {
                MostrarAdvertencia(mensajeError);
                return;
            }

            var jugadorActualizado = MapearCamposAEntidad();
            jugadorActualizado.IdJugador = _idJugadorSeleccionado;

            try
            {
                EjecutarComandoUpdate(jugadorActualizado);
                MostrarInformacion("Los datos del jugador han sido actualizados.");
                LimpiarFormulario();
                RefrescarCatalogo();
            }
            catch (Exception ex)
            {
                MostrarError($"No se pudieron guardar las modificaciones: {ex.Message}");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idJugadorSeleccionado == 0)
            {
                MostrarAdvertencia("Seleccione el jugador que desea dar de baja.");
                return;
            }

            var confirmacion = MessageBox.Show("¿Está completamente seguro de eliminar este registro?", "Confirmar Acción", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion != DialogResult.Yes) return;

            try
            {
                EjecutarComandoDelete(_idJugadorSeleccionado);
                MostrarInformacion("El registro ha sido removido del sistema.");
                LimpiarFormulario();
                RefrescarCatalogo();
            }
            catch (Exception ex)
            {
                MostrarError($"El jugador no puede ser eliminado porque posee un historial de partidas activo.\nDetalle técnico: {ex.Message}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private DataTable ObtenerListadoJugadores()
        {
            string query = "SELECT Id_Jugador AS ID, Nombre, Carnet, Saldo, FechaRegistro AS [Fecha Registro] FROM Jugador ORDER BY Id_Jugador DESC";
            using (var con = new SqlConnection(_connectionString))
            using (var da = new SqlDataAdapter(query, con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private void EjecutarComandoInsert(Jugador jugador)
        {
            string query = "INSERT INTO Jugador (Nombre, Carnet, Saldo) VALUES (@Nombre, @Carnet, @Saldo)";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                cmd.Parameters.AddWithValue("@Carnet", jugador.Carnet);
                cmd.Parameters.AddWithValue("@Saldo", jugador.Saldo);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EjecutarComandoUpdate(Jugador jugador)
        {
            string query = "UPDATE Jugador SET Nombre = @Nombre, Carnet = @Carnet, Saldo = @Saldo WHERE Id_Jugador = @Id";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Nombre", jugador.Nombre);
                cmd.Parameters.AddWithValue("@Carnet", jugador.Carnet);
                cmd.Parameters.AddWithValue("@Saldo", jugador.Saldo);
                cmd.Parameters.AddWithValue("@Id", jugador.IdJugador);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void EjecutarComandoDelete(int id)
        {
            string query = "DELETE FROM Jugador WHERE Id_Jugador = @Id";
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private bool ValidarCamposFormulario(out string mensaje)
        {
            mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                mensaje = "El campo 'Nombre' no puede estar vacío.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCarnet.Text))
            {
                mensaje = "El campo 'Carnet' es requerido para el registro académico.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtSaldo.Text) && !decimal.TryParse(txtSaldo.Text, out _))
            {
                mensaje = "El saldo inicial debe ser un valor numérico válido (Ejemplo: 500.00).";
                return false;
            }

            return true;
        }

        private Jugador MapearCamposAEntidad()
        {
            return new Jugador
            {
                Nombre = txtNombre.Text.Trim(),
                Carnet = txtCarnet.Text.Trim(),
                Saldo = string.IsNullOrWhiteSpace(txtSaldo.Text) ? 1000.00m : Convert.ToDecimal(txtSaldo.Text)
            };
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtCarnet.Clear();
            txtSaldo.Clear();
            _idJugadorSeleccionado = 0;
            txtNombre.Focus();
        }

        private void MostrarInformacion(string mensaje) => MessageBox.Show(mensaje, "Operación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private void MostrarAdvertencia(string mensaje) => MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void MostrarError(string mensaje) => MessageBox.Show(mensaje, "Error del Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public class Jugador
    {
        public int IdJugador { get; set; }
        public string Nombre { get; set; }
        public string Carnet { get; set; }
        public decimal Saldo { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
