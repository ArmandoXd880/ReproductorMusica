using NAudio.Wave; 
using System;
using System.Collections.Generic;
using System.Diagnostics; 
using System.Drawing; 
using System.IO;     
using System.Windows.Forms;
using TagLib;         

namespace ReproductorMusica
{
    public partial class Form1 : Form
    {
        private IWavePlayer waveOutDevice;
        private AudioFileReader audioFileReader;
        private List<string> rutasArchivos = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvPropiedades.ColumnCount = 2;
            dgvPropiedades.Columns[0].Name = "Propiedad";
            dgvPropiedades.Columns[1].Name = "Valor";
            dgvPropiedades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPropiedades.ReadOnly = true;
            dgvPropiedades.RowHeadersVisible = false;
            dgvPropiedades.AllowUserToAddRows = false;

            trackBarVolumen.Minimum = 0;
            trackBarVolumen.Maximum = 100;
            trackBarVolumen.Value = 50;
            timerReproduccion.Interval = 1000;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Todos los archivos|*.mp3;*.m3u|Canciones MP3|*.mp3|Listas M3U|*.m3u";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(ofd.FileName).ToLower();

                if (extension == ".m3u" || extension == ".txt")
                {
                    CargarListaM3U(ofd.FileName);
                }
                else
                {
                    foreach (string archivo in ofd.FileNames)
                    {
                        AgregarCancion(archivo);
                    }
                }
            }
        }

        private void AgregarCancion(string ruta)
        {
            if (!rutasArchivos.Contains(ruta))
            {
                rutasArchivos.Add(ruta);
                lstCanciones.Items.Add(Path.GetFileName(ruta));
            }
        }

        private void CargarListaM3U(string rutaArchivo)
        {
            try
            {
                rutasArchivos.Clear();
                lstCanciones.Items.Clear();
                DetenerAudio();

                string[] lineas = System.IO.File.ReadAllLines(rutaArchivo);
                int contador = 0;

                foreach (string linea in lineas)
                {
                    string rutaLimpia = linea.Trim();
                    if (!string.IsNullOrWhiteSpace(rutaLimpia) && !rutaLimpia.StartsWith("#"))
                    {
                        if (System.IO.File.Exists(rutaLimpia))
                        {
                            AgregarCancion(rutaLimpia);
                            contador++;
                        }
                    }
                }
                MessageBox.Show($"Se cargaron {contador} canciones de la lista.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer lista: " + ex.Message);
            }
        }

        private void lstCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndex != -1)
            {
                string ruta = rutasArchivos[lstCanciones.SelectedIndex];
                MostrarMetadatos(ruta);
                MostrarPortada(ruta);
            }
        }

        private void MostrarMetadatos(string ruta)
        {
            dgvPropiedades.Rows.Clear();
            if (Controls.ContainsKey("txtLetra")) Controls["txtLetra"].Text = "";

            try
            {
                var tfile = TagLib.File.Create(ruta);

                dgvPropiedades.Rows.Add("Título", tfile.Tag.Title ?? "Sin Título");
                dgvPropiedades.Rows.Add("Artista", tfile.Tag.FirstPerformer ?? "Desconocido");
                dgvPropiedades.Rows.Add("Álbum", tfile.Tag.Album ?? "-");
                dgvPropiedades.Rows.Add("Año", tfile.Tag.Year > 0 ? tfile.Tag.Year.ToString() : "-");
                dgvPropiedades.Rows.Add("Duración", tfile.Properties.Duration.ToString(@"mm\:ss"));

                if (Controls.ContainsKey("txtLetra"))
                    Controls["txtLetra"].Text = tfile.Tag.Lyrics ?? "Letra no disponible.";
            }
            catch { }
        }

        private void MostrarPortada(string ruta)
        {
            if (pbPortada.Image != null) pbPortada.Image.Dispose();
            pbPortada.Image = null;

            try
            {
                var tfile = TagLib.File.Create(ruta);
                if (tfile.Tag.Pictures.Length > 0)
                {
                    var bin = (byte[])(tfile.Tag.Pictures[0].Data.Data);
                    using (MemoryStream ms = new MemoryStream(bin))
                    {
                        pbPortada.Image = Image.FromStream(ms);
                    }
                }
            }
            catch { }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (waveOutDevice != null && waveOutDevice.PlaybackState == PlaybackState.Paused)
            {
                waveOutDevice.Play();
                timerReproduccion.Start();
                return;
            }

            if (lstCanciones.SelectedIndex == -1)
            {
                if (lstCanciones.Items.Count > 0) lstCanciones.SelectedIndex = 0;
                else return;
            }

            ReproducirArchivo(rutasArchivos[lstCanciones.SelectedIndex]);
        }

        private void ReproducirArchivo(string ruta)
        {
            DetenerAudio();
            try
            {
                audioFileReader = new AudioFileReader(ruta);
                waveOutDevice = new WaveOutEvent();
                waveOutDevice.Init(audioFileReader);

                audioFileReader.Volume = trackBarVolumen.Value / 100f;
                trackBarTiempo.Minimum = 0;
                trackBarTiempo.Maximum = (int)audioFileReader.TotalTime.TotalSeconds;
                trackBarTiempo.Value = 0;

                waveOutDevice.Play();

                lblCancionActual.Text = Path.GetFileNameWithoutExtension(ruta);
                timerReproduccion.Start();

                MostrarMetadatos(ruta);
                MostrarPortada(ruta);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (waveOutDevice != null) { waveOutDevice.Pause(); timerReproduccion.Stop(); }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            DetenerAudio();
            trackBarTiempo.Value = 0;
            lblCancionActual.Text = "Detenido";
            pbPortada.Image = null;
        }

        private void DetenerAudio()
        {
            timerReproduccion.Stop();
            if (waveOutDevice != null) { waveOutDevice.Stop(); waveOutDevice.Dispose(); waveOutDevice = null; }
            if (audioFileReader != null) { audioFileReader.Dispose(); audioFileReader = null; }
        }

        private void timerReproduccion_Tick(object sender, EventArgs e)
        {
            if (audioFileReader != null && waveOutDevice.PlaybackState == PlaybackState.Playing)
            {
                if (audioFileReader.CurrentTime.TotalSeconds <= trackBarTiempo.Maximum)
                    trackBarTiempo.Value = (int)audioFileReader.CurrentTime.TotalSeconds;
            }
        }

        private void trackBarTiempo_Scroll(object sender, EventArgs e)
        {
            if (audioFileReader != null) audioFileReader.CurrentTime = TimeSpan.FromSeconds(trackBarTiempo.Value);
        }

        private void trackBarVolumen_Scroll(object sender, EventArgs e)
        {
            if (audioFileReader != null) audioFileReader.Volume = trackBarVolumen.Value / 100f;
        }
        private void AbrirCarpetaSegura(string rutaCarpeta)
        {
            try
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = rutaCarpeta,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch { }
        }

        private void GuardarM3U(List<string> listaAGuardar, string nombreDefecto)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Lista M3U|*.m3u";
            sfd.FileName = nombreDefecto;
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    System.IO.File.WriteAllLines(sfd.FileName, listaAGuardar);

                    string carpeta = Path.GetDirectoryName(sfd.FileName);
                    AbrirCarpetaSegura(carpeta);

                    MessageBox.Show("Lista guardada correctamente.");
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnGuardarLista_Click(object sender, EventArgs e)
        {
            if (rutasArchivos.Count == 0) return;
            GuardarM3U(rutasArchivos, "MiListaCompleta.m3u");
        }

        private void btnGuardarSeleccion_Click(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Selecciona canciones con Ctrl + Click.");
                return;
            }

            List<string> seleccion = new List<string>();
            foreach (int index in lstCanciones.SelectedIndices)
            {
                seleccion.Add(rutasArchivos[index]);
            }
            GuardarM3U(seleccion, "MiSeleccion.m3u");
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndex == -1) return;
            int index = lstCanciones.SelectedIndex;

            if (MessageBox.Show("¿Eliminar del disco?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    DetenerAudio();
                    System.IO.File.Delete(rutasArchivos[index]);
                    rutasArchivos.RemoveAt(index);
                    lstCanciones.Items.RemoveAt(index);
                    pbPortada.Image = null;
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndex == -1) return;
            string origen = rutasArchivos[lstCanciones.SelectedIndex];
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = Path.GetFileName(origen);
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.Copy(origen, sfd.FileName, true);
                MessageBox.Show("Copiado.");
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            if (lstCanciones.SelectedIndex == -1) return;
            string origen = rutasArchivos[lstCanciones.SelectedIndex];
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.FileName = Path.GetFileName(origen);
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                DetenerAudio();
                System.IO.File.Move(origen, sfd.FileName);
                rutasArchivos[lstCanciones.SelectedIndex] = sfd.FileName;
                MessageBox.Show("Movido.");
            }
        }
    }
}