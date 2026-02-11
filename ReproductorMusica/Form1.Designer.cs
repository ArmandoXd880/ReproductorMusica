namespace ReproductorMusica
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dgvPropiedades = new DataGridView();
            btnCargar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            btnEliminar = new Button();
            btnStop = new Button();
            btnPlay = new Button();
            btnPause = new Button();
            trackBarTiempo = new TrackBar();
            trackBarVolumen = new TrackBar();
            timerReproduccion = new System.Windows.Forms.Timer(components);
            lblCancionActual = new Label();
            lstCanciones = new ListBox();
            pbPortada = new PictureBox();
            btnGuardarSeleccion = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarTiempo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolumen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPortada).BeginInit();
            SuspendLayout();
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.BackgroundColor = Color.RosyBrown;
            dgvPropiedades.BorderStyle = BorderStyle.Fixed3D;
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(32, 59);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.Size = new Size(492, 351);
            dgvPropiedades.TabIndex = 0;
            // 
            // btnCargar
            // 
            btnCargar.FlatStyle = FlatStyle.Popup;
            btnCargar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnCargar.Location = new Point(41, 428);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(75, 23);
            btnCargar.TabIndex = 2;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.FlatStyle = FlatStyle.Popup;
            btnCopiar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnCopiar.Location = new Point(136, 428);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(75, 23);
            btnCopiar.TabIndex = 3;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
            btnMover.FlatStyle = FlatStyle.Popup;
            btnMover.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnMover.Location = new Point(234, 428);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(75, 23);
            btnMover.TabIndex = 4;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnEliminar.Location = new Point(325, 428);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnStop
            // 
            btnStop.FlatStyle = FlatStyle.Popup;
            btnStop.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnStop.Location = new Point(718, 374);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(75, 23);
            btnStop.TabIndex = 6;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnPlay
            // 
            btnPlay.FlatStyle = FlatStyle.Popup;
            btnPlay.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnPlay.Location = new Point(560, 374);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(75, 23);
            btnPlay.TabIndex = 7;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.FlatStyle = FlatStyle.Popup;
            btnPause.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnPause.Location = new Point(637, 374);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 8;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // trackBarTiempo
            // 
            trackBarTiempo.BackColor = SystemColors.GradientActiveCaption;
            trackBarTiempo.Cursor = Cursors.Hand;
            trackBarTiempo.Location = new Point(560, 428);
            trackBarTiempo.Maximum = 100;
            trackBarTiempo.Name = "trackBarTiempo";
            trackBarTiempo.Size = new Size(104, 45);
            trackBarTiempo.TabIndex = 9;
            trackBarTiempo.Scroll += trackBarTiempo_Scroll;
            // 
            // trackBarVolumen
            // 
            trackBarVolumen.BackColor = SystemColors.GradientInactiveCaption;
            trackBarVolumen.Cursor = Cursors.Hand;
            trackBarVolumen.Location = new Point(689, 428);
            trackBarVolumen.Maximum = 100;
            trackBarVolumen.Name = "trackBarVolumen";
            trackBarVolumen.Size = new Size(104, 45);
            trackBarVolumen.TabIndex = 10;
            trackBarVolumen.TickStyle = TickStyle.Both;
            trackBarVolumen.Value = 50;
            trackBarVolumen.Scroll += trackBarVolumen_Scroll;
            // 
            // lblCancionActual
            // 
            lblCancionActual.AutoSize = true;
            lblCancionActual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCancionActual.Location = new Point(163, 23);
            lblCancionActual.Name = "lblCancionActual";
            lblCancionActual.Size = new Size(209, 21);
            lblCancionActual.TabIndex = 11;
            lblCancionActual.Text = "Cancion Reproduicendose";
            // 
            // lstCanciones
            // 
            lstCanciones.BackColor = SystemColors.GradientInactiveCaption;
            lstCanciones.FormattingEnabled = true;
            lstCanciones.ItemHeight = 15;
            lstCanciones.Location = new Point(544, 59);
            lstCanciones.Name = "lstCanciones";
            lstCanciones.SelectionMode = SelectionMode.MultiExtended;
            lstCanciones.Size = new Size(269, 274);
            lstCanciones.TabIndex = 12;
            lstCanciones.SelectedIndexChanged += lstCanciones_SelectedIndexChanged;
            // 
            // pbPortada
            // 
            pbPortada.BorderStyle = BorderStyle.FixedSingle;
            pbPortada.Location = new Point(852, 79);
            pbPortada.Name = "pbPortada";
            pbPortada.Size = new Size(217, 234);
            pbPortada.SizeMode = PictureBoxSizeMode.Zoom;
            pbPortada.TabIndex = 13;
            pbPortada.TabStop = false;
            // 
            // btnGuardarSeleccion
            // 
            btnGuardarSeleccion.FlatStyle = FlatStyle.Popup;
            btnGuardarSeleccion.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            btnGuardarSeleccion.Location = new Point(416, 428);
            btnGuardarSeleccion.Name = "btnGuardarSeleccion";
            btnGuardarSeleccion.Size = new Size(75, 23);
            btnGuardarSeleccion.TabIndex = 14;
            btnGuardarSeleccion.Text = "Guardar";
            btnGuardarSeleccion.UseVisualStyleBackColor = true;
            btnGuardarSeleccion.Click += btnGuardarLista_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1146, 520);
            Controls.Add(btnGuardarSeleccion);
            Controls.Add(pbPortada);
            Controls.Add(lstCanciones);
            Controls.Add(lblCancionActual);
            Controls.Add(trackBarVolumen);
            Controls.Add(trackBarTiempo);
            Controls.Add(btnPause);
            Controls.Add(btnPlay);
            Controls.Add(btnStop);
            Controls.Add(btnEliminar);
            Controls.Add(btnMover);
            Controls.Add(btnCopiar);
            Controls.Add(btnCargar);
            Controls.Add(dgvPropiedades);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarTiempo).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolumen).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPortada).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPropiedades;
        private Button btnCargar;
        private Button btnCopiar;
        private Button btnMover;
        private Button btnEliminar;
        private Button btnStop;
        private Button btnPlay;
        private Button btnPause;
        private TrackBar trackBarTiempo;
        private TrackBar trackBarVolumen;
        private System.Windows.Forms.Timer timerReproduccion;
        private Label lblCancionActual;
        private ListBox lstCanciones;
        private PictureBox pbPortada;
        private Button btnGuardarSeleccion;
    }
}
