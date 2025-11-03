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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            TreeNode nodoRaiz = new TreeNode("UAM");
            TreeNode nodeHijo1 = new TreeNode("FIA");
            TreeNode nodeHijo2 = new TreeNode("FCAE");
            TreeNode isi = new TreeNode("Ingenieria en Sistemas");
            TreeNode ii = new TreeNode("Ingenieria Industrial");
            TreeNode contabilidad = new TreeNode("Licenciatura en Contabilidad");

            nodeHijo1.Nodes.Add(isi);
            nodeHijo2.Nodes.Add(ii);
            nodeHijo2.Nodes.Add(contabilidad);

            nodoRaiz.Nodes.Add(nodeHijo1);
            nodoRaiz.Nodes.Add(nodeHijo2);
            tvArbol.Nodes.Add(nodoRaiz);
            tvArbol.ExpandAll();
        }

        private void tbArbol_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
