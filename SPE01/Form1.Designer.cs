namespace SPE01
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            msMenu = new MenuStrip();
            tsmEdicion = new ToolStripMenuItem();
            tsmOpciones = new ToolStripMenuItem();
            txtEditor = new TextBox();
            tsHerramientas = new ToolStrip();
            tsbCrear = new ToolStripButton();
            tsbFuente = new ToolStripButton();
            tsbLimpiar = new ToolStripButton();
            tsbGuardar = new ToolStripButton();
            tsbCerrar = new ToolStripButton();
            ssEstado = new StatusStrip();
            tspbGuardado = new ToolStripProgressBar();
            tsslEstadoEdicion = new ToolStripStatusLabel();
            tsslCursor = new ToolStripStatusLabel();
            tsslHoraSistema = new ToolStripStatusLabel();
            msMenu.SuspendLayout();
            tsHerramientas.SuspendLayout();
            ssEstado.SuspendLayout();
            SuspendLayout();
            // 
            // msMenu
            // 
            msMenu.ImageScalingSize = new Size(20, 20);
            msMenu.Items.AddRange(new ToolStripItem[] { tsmEdicion, tsmOpciones });
            msMenu.Location = new Point(0, 0);
            msMenu.Name = "msMenu";
            msMenu.ShowItemToolTips = true;
            msMenu.Size = new Size(800, 28);
            msMenu.TabIndex = 0;
            msMenu.Text = "menuStrip1";
            // 
            // tsmEdicion
            // 
            tsmEdicion.Name = "tsmEdicion";
            tsmEdicion.Size = new Size(72, 24);
            tsmEdicion.Text = "Edición";
            tsmEdicion.Click += tsmEdicion_Click;
            // 
            // tsmOpciones
            // 
            tsmOpciones.Name = "tsmOpciones";
            tsmOpciones.Size = new Size(85, 24);
            tsmOpciones.Text = "Opciones";
            tsmOpciones.Click += tsmOpciones_Click;
            // 
            // txtEditor
            // 
            txtEditor.Location = new Point(12, 65);
            txtEditor.Multiline = true;
            txtEditor.Name = "txtEditor";
            txtEditor.Size = new Size(776, 343);
            txtEditor.TabIndex = 1;
            txtEditor.Click += txtEditor_TextChanged;
            txtEditor.TextChanged += txtEditor_TextChanged;
            // 
            // tsHerramientas
            // 
            tsHerramientas.BackColor = Color.Wheat;
            tsHerramientas.ImageScalingSize = new Size(20, 20);
            tsHerramientas.Items.AddRange(new ToolStripItem[] { tsbCrear, tsbFuente, tsbLimpiar, tsbGuardar, tsbCerrar });
            tsHerramientas.Location = new Point(0, 28);
            tsHerramientas.Name = "tsHerramientas";
            tsHerramientas.Size = new Size(800, 27);
            tsHerramientas.TabIndex = 2;
            tsHerramientas.Text = "toolStrip1";
            // 
            // tsbCrear
            // 
            tsbCrear.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbCrear.Image = (Image)resources.GetObject("tsbCrear.Image");
            tsbCrear.ImageTransparentColor = Color.Magenta;
            tsbCrear.Name = "tsbCrear";
            tsbCrear.Size = new Size(102, 24);
            tsbCrear.Text = "Crear Archivo";
            tsbCrear.Click += tsbCrear_Click;
            // 
            // tsbFuente
            // 
            tsbFuente.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbFuente.Image = (Image)resources.GetObject("tsbFuente.Image");
            tsbFuente.ImageTransparentColor = Color.Magenta;
            tsbFuente.Name = "tsbFuente";
            tsbFuente.Size = new Size(57, 24);
            tsbFuente.Text = "Fuente";
            tsbFuente.Click += tsbFuente_Click;
            // 
            // tsbLimpiar
            // 
            tsbLimpiar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbLimpiar.Image = (Image)resources.GetObject("tsbLimpiar.Image");
            tsbLimpiar.ImageTransparentColor = Color.Magenta;
            tsbLimpiar.Name = "tsbLimpiar";
            tsbLimpiar.Size = new Size(63, 24);
            tsbLimpiar.Text = "Limpiar";
            tsbLimpiar.Click += tsbLimpiar_Click;
            // 
            // tsbGuardar
            // 
            tsbGuardar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGuardar.Image = (Image)resources.GetObject("tsbGuardar.Image");
            tsbGuardar.ImageTransparentColor = Color.Magenta;
            tsbGuardar.Name = "tsbGuardar";
            tsbGuardar.Size = new Size(66, 24);
            tsbGuardar.Text = "Guardar";
            tsbGuardar.Click += tsbGuardar_Click;
            // 
            // tsbCerrar
            // 
            tsbCerrar.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbCerrar.Image = (Image)resources.GetObject("tsbCerrar.Image");
            tsbCerrar.ImageTransparentColor = Color.Maroon;
            tsbCerrar.Name = "tsbCerrar";
            tsbCerrar.Size = new Size(53, 24);
            tsbCerrar.Text = "Cerrar";
            tsbCerrar.Click += tsmCerrar_Click;
            // 
            // ssEstado
            // 
            ssEstado.ImageScalingSize = new Size(20, 20);
            ssEstado.Items.AddRange(new ToolStripItem[] { tspbGuardado, tsslEstadoEdicion, tsslCursor, tsslHoraSistema });
            ssEstado.Location = new Point(0, 426);
            ssEstado.Name = "ssEstado";
            ssEstado.Size = new Size(800, 24);
            ssEstado.TabIndex = 5;
            // 
            // tspbGuardado
            // 
            tspbGuardado.Name = "tspbGuardado";
            tspbGuardado.Size = new Size(100, 16);
            // 
            // tsslEstadoEdicion
            // 
            tsslEstadoEdicion.BorderSides = ToolStripStatusLabelBorderSides.Right;
            tsslEstadoEdicion.BorderStyle = Border3DStyle.Etched;
            tsslEstadoEdicion.Name = "tsslEstadoEdicion";
            tsslEstadoEdicion.Size = new Size(683, 18);
            tsslEstadoEdicion.Spring = true;
            // 
            // tsslCursor
            // 
            tsslCursor.Name = "tsslCursor";
            tsslCursor.Size = new Size(0, 18);
            // 
            // tsslHoraSistema
            // 
            tsslHoraSistema.Name = "tsslHoraSistema";
            tsslHoraSistema.Size = new Size(0, 18);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ssEstado);
            Controls.Add(tsHerramientas);
            Controls.Add(txtEditor);
            Controls.Add(msMenu);
            MainMenuStrip = msMenu;
            Name = "Form1";
            Text = "MiniWord";
            Load += Form1_Load;
            msMenu.ResumeLayout(false);
            msMenu.PerformLayout();
            tsHerramientas.ResumeLayout(false);
            tsHerramientas.PerformLayout();
            ssEstado.ResumeLayout(false);
            ssEstado.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msMenu;
        private ToolStripMenuItem tsmEdicion;
        private ToolStripMenuItem tsmOpciones;
        private TextBox txtEditor;
        private ToolStrip tsHerramientas;
        private ToolStripButton tsbCrear;
        private ToolStripButton tsbFuente;
        private ToolStripButton toolStripButton3;
        private ToolStripButton tsbGuardar;
        private ToolStripButton tsbCerrar;
        private StatusStrip ssEstado;
        private ToolStripProgressBar tspbGuardado;
        private ToolStripStatusLabel tsslEstadoEdicion;
        private ToolStripStatusLabel tsslCursor;
        private ToolStripStatusLabel tsslHoraSistema;
        private ToolStripButton tsbLimpiar;
    }
}
