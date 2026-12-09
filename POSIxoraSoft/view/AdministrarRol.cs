using System;
using System.Windows.Forms;
using POSIxoraSoft.Model;
using POSIxoraSoft.Repositories;

namespace POSIxoraSoft.View
{
    public partial class AdministrarRol : Form
    {
        private readonly RolRepository _rolRepository;
        private int _idSeleccionado;

        public AdministrarRol()
        {
            InitializeComponent();
            _rolRepository = new RolRepository();
        }

        private void AdministrarRol_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            LimpiarFormulario();
            CargarRoles();
        }

        private void ConfigurarGrid()
        {
            dgvRoles.AutoGenerateColumns = false;
            dgvRoles.Columns.Clear();

            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IDROL",
                HeaderText = "ID",
                Name = "colId",
                Width = 60,
                ReadOnly = true
            });
            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NOMBRE",
                HeaderText = "Nombre",
                Name = "colNombre",
                Width = 180,
                ReadOnly = true
            });
            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DESCRIPCION",
                HeaderText = "Descripción",
                Name = "colDescripcion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });
            dgvRoles.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "BACTIVO",
                HeaderText = "Activo",
                Name = "colActivo",
                Width = 60,
                ReadOnly = true
            });
            dgvRoles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DTFECHACREACION",
                HeaderText = "Fecha creación",
                Name = "colFecha",
                Width = 140,
                ReadOnly = true,
                DefaultCellStyle = { Format = "yyyy-MM-dd HH:mm" }
            });

            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.MultiSelect = false;
            dgvRoles.ReadOnly = true;
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AllowUserToDeleteRows = false;
            dgvRoles.RowHeadersVisible = false;
        }

        private void CargarRoles()
        {
            try
            {
                dgvRoles.DataSource = null;
                dgvRoles.DataSource = _rolRepository.Listar();
                dgvRoles.ClearSelection();
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar los roles.", ex);
            }
        }

        private void dgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRoles.CurrentRow == null || dgvRoles.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var rol = dgvRoles.CurrentRow.DataBoundItem as Rol;
            if (rol == null)
            {
                return;
            }

            _idSeleccionado = rol.IDROL;
            txtNombre.Text = rol.NOMBRE;
            txtDescripcion.Text = rol.DESCRIPCION;
            chkActivo.Checked = rol.BACTIVO;
            btnCambiarEstado.Text = rol.BACTIVO ? "Desactivar" : "Activar";
            btnCambiarEstado.Enabled = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var rol = new Rol
                {
                    IDROL = _idSeleccionado,
                    NOMBRE = txtNombre.Text.Trim(),
                    DESCRIPCION = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                    BACTIVO = chkActivo.Checked,
                    DTFECHACREACION = DateTime.Now
                };

                if (_idSeleccionado == 0)
                {
                    int nuevoId = _rolRepository.Insertar(rol);
                    MessageBox.Show("Rol creado correctamente. ID: " + nuevoId, "Rol",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _rolRepository.Actualizar(rol);
                    MessageBox.Show("Rol actualizado correctamente.", "Rol",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarFormulario();
                CargarRoles();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("Error al guardar el rol.", ex);
            }
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un rol de la lista.", "Rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool nuevoEstado = !chkActivo.Checked;
            string accion = nuevoEstado ? "activar" : "desactivar";

            var confirm = MessageBox.Show(
                "¿Desea " + accion + " el rol seleccionado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _rolRepository.CambiarEstado(_idSeleccionado, nuevoEstado);
                MessageBox.Show("Rol " + (nuevoEstado ? "activado" : "desactivado") + " correctamente.", "Rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                CargarRoles();
            }
            catch (Exception ex)
            {
                MostrarError("Error al cambiar el estado del rol.", ex);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            CargarRoles();
        }

        private void LimpiarFormulario()
        {
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            chkActivo.Checked = true;
            btnCambiarEstado.Text = "Desactivar";
            btnCambiarEstado.Enabled = false;
            dgvRoles.ClearSelection();
            txtNombre.Focus();
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show(mensaje + "\n\nDetalle: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
