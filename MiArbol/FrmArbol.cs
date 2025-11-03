using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiArbol
{
    public partial class FrmArbol : Form
    {
        private TreeNode nodoPrincipal;

        public FrmArbol()
        {
            InitializeComponent();
            nodoPrincipal = null;

            tvArbol.DrawMode = TreeViewDrawMode.OwnerDrawText;
            tvArbol.HideSelection = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void tbIngresar_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string valorIngresado = tbIngresar.Text;

            if (string.IsNullOrWhiteSpace(valorIngresado))
            {
                MessageBox.Show("Por favor ingresa un valor válido.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nodoPrincipal == null)
            {
                nodoPrincipal = new TreeNode(valorIngresado);
                tvArbol.Nodes.Add(nodoPrincipal);
                tvArbol.SelectedNode = nodoPrincipal;
                nodoPrincipal.Expand();
            }
            else
            {
                TreeNode parent = tvArbol.SelectedNode ?? nodoPrincipal;
                TreeNode nuevoHijo = new TreeNode(valorIngresado);
                parent.Nodes.Add(nuevoHijo);
                parent.Expand();
                tvArbol.SelectedNode = nuevoHijo;
            }

            tbIngresar.Clear();
            tbIngresar.Focus();
        }

        private void tvArbol_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if ((e.State & TreeNodeStates.Selected) == TreeNodeStates.Selected)
            {
                using (Brush bg = new SolidBrush(Color.BlueViolet))
                {
                    e.Graphics.FillRectangle(bg, e.Bounds);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    e.Node.Text,
                    tvArbol.Font,
                    e.Bounds,
                    Color.White,
                    TextFormatFlags.GlyphOverhangPadding);
            }
            else
            {
                e.DrawDefault = true;
            }
        }
    }
}
