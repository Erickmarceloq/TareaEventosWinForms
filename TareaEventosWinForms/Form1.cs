using System;
using System.Drawing;
using System.Windows.Forms;

namespace TareaEventosWinForms
{
    public partial class Form1 : Form
    {
        private int contadorTimer = 0;

        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            
            lblEstado.Click += (sender, e) => {
                lblEstado.Text = "Estado: ¡Hiciste click con Lambda!";
                lblEstado.ForeColor = Color.Green;
            };

            
            txtDigitos.KeyPress += (sender, e) => {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };

            
            panelDrop.DragEnter += (sender, e) => {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effect = DragDropEffects.Copy;
                else
                    e.Effect = DragDropEffects.None;
            };

            panelDrop.DragDrop += (sender, e) => {
                string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (archivos.Length > 0)
                {
                    try
                    {
                        panelDrop.BackgroundImage = Image.FromFile(archivos[0]);
                        panelDrop.BackgroundImageLayout = ImageLayout.Stretch;
                        lblEstado.Text = "Estado: ¡Imagen cargada con éxito!";
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("El archivo seleccionado no es una imagen válida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            
            btnIniciarTimer.Click += (sender, e) => {
                contadorTimer = 0;
                timerTarea.Start();
                btnIniciarTimer.Text = "Timer Corriendo...";
                lblEstado.Text = $"Timer: {contadorTimer} seg";
            };

            
            timerTarea.Tick += (sender, e) => {
                contadorTimer++;
                lblEstado.Text = $"Timer: {contadorTimer} seg";
            };
        }
    }
}