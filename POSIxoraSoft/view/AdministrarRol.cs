using POSIxoraSoft.dbConfig;
using POSIxoraSoft.DTO;
using POSIxoraSoft.mapper;
using POSIxoraSoft.Model;
using POSIxoraSoft.Repositories;
using POSIxoraSoft.services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace POSIxoraSoft.View
{
    public partial class AdministrarRol : Form
    {
        private int _idSeleccionado;
        private DateTime _dtFechaCreacion;
        
        private RolServices _rolServices;
        public AdministrarRol()
        {
            InitializeComponent();
            _rolServices = new RolServices();
        }

        private void AdministrarRol_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarRoles();
            LimpiarFormulario();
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
            btnEliminar.Enabled = false;
        }

        private void CargarRoles()
        {
            try
            {
                dgvRoles.DataSource = null;
                var rolesDTO = _rolServices.cargarListaRol();
                dgvRoles.DataSource = rolesDTO;
                dgvRoles.ClearSelection();
                btnEliminar.Enabled = false;
            }
            catch (Exception ex)
            {
                util.Util.ShowInnerException("Error al guardar el rol.", ex);
            }
        }

        private void dgvRoles_SelectionChanged(object sender, EventArgs e)
        {
            
            if (util.Util.isNull(dgvRoles.CurrentRow) ||
                util.Util.isNull(dgvRoles.CurrentRow.DataBoundItem))
            {
                return;
            }

            var rol = dgvRoles.CurrentRow.DataBoundItem as RolDTO;

            _idSeleccionado = rol.IDROL;
            _dtFechaCreacion = rol.DTFECHACREACION;
            txtNombre.Text = rol.NOMBRE;
            txtDescripcion.Text = rol.DESCRIPCION;
            btnEliminar.Text = "Eliminar" ;
            btnEliminar.Enabled = true;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Rol rol = new Rol
                {
                    IDROL = _idSeleccionado,
                    NOMBRE = txtNombre.Text.Trim(),
                    DESCRIPCION = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                    BACTIVO = true,
                    DTFECHACREACION = DateTime.Now
                };

                if (_idSeleccionado == 0)
                {
                    int nuevoId = _rolServices.registrarNuevoRol(rol);
                    MessageBox.Show("Rol creado correctamente. ID: " + nuevoId, "Rol",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    rol.DTFECHACREACION = _dtFechaCreacion;
                    _rolServices.modificarRol(rol);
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
                util.Util.ShowInnerException("Error al guardar el rol.", ex);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un rol de la lista.", "Rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string accion = "eliminar" ;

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
                MessageBox.Show("Rol eliminado correctamente.", "Rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _rolServices.eliminarRol(_idSeleccionado);
                CargarRoles();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                util.Util.ShowInnerException("Error al guardar el rol.", ex);
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarRoles();
            LimpiarFormulario();
        }

        //Elimina lógicamente un rol, no elimina el registro de la base de datos
        private void LimpiarFormulario()
        {
            _idSeleccionado = 0;
            txtNombre.Clear();
            txtDescripcion.Clear();
            btnEliminar.Text = "Eliminar";
            btnEliminar.Enabled = false;
            dgvRoles.ClearSelection();
            txtNombre.Focus();
        }
    }
}
