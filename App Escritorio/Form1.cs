using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_Escritorio
{
    public partial class Form1 : Form
    {
        Api api = new Api();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void btnGet_Click(object sender, EventArgs e)
        {
            string res = await api.get();
            txtResultado.Text = res;
        }

        private async void btnGetId_Click(object sender, EventArgs e)
        {
            string res = await api.getId(txtId.Text);
            txtResultado.Text = res;
        }

        private async void btnPost_Click(object sender, EventArgs e)
        {
            string json = "{ \"nombre\": \"" + txtNombre.Text + "\", \"precio\": " + txtPrecio.Text + " }";
            string res = await api.post(json);
            txtResultado.Text = res;
        }

        private async void btnPut_Click(object sender, EventArgs e)
        {
            string json = "{ \"id\": " + txtId.Text + ", \"nombre\": \"" + txtNombre.Text + "\", \"precio\": " + txtPrecio.Text + " }";
            string res = await api.put(txtId.Text, json);
            txtResultado.Text = res;
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            string res = await api.delete(txtId.Text);
            txtResultado.Text = res;
        }
    }
}
