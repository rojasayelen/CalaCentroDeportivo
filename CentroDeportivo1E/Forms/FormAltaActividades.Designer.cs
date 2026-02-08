namespace CentroDeportivo1E.Forms
{
    partial class FormAltaActividades
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAltaActividades));
            labelIngreseDescripcionActividad = new Label();
            label2 = new Label();
            txtDescripcionActividad = new TextBox();
            txtIngresoValor = new TextBox();
            btnCancelar = new Button();
            btnAgregarActividad = new Button();
            dgvActividades = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvActividades).BeginInit();
            SuspendLayout();
            // 
            // labelIngreseDescripcionActividad
            // 
            labelIngreseDescripcionActividad.AutoSize = true;
            labelIngreseDescripcionActividad.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            labelIngreseDescripcionActividad.Location = new Point(54, 108);
            labelIngreseDescripcionActividad.Name = "labelIngreseDescripcionActividad";
            labelIngreseDescripcionActividad.Size = new Size(213, 25);
            labelIngreseDescripcionActividad.TabIndex = 0;
            labelIngreseDescripcionActividad.Text = "Nombre Actividad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(54, 197);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 1;
            label2.Text = "Precio";
            // 
            // txtDescripcionActividad
            // 
            txtDescripcionActividad.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtDescripcionActividad.Location = new Point(54, 135);
            txtDescripcionActividad.Multiline = true;
            txtDescripcionActividad.Name = "txtDescripcionActividad";
            txtDescripcionActividad.Size = new Size(353, 35);
            txtDescripcionActividad.TabIndex = 1;
            txtDescripcionActividad.TextChanged += txtDescripcionActividad_TextChanged;
            // 
            // txtIngresoValor
            // 
            txtIngresoValor.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            txtIngresoValor.Location = new Point(54, 224);
            txtIngresoValor.Multiline = true;
            txtIngresoValor.Name = "txtIngresoValor";
            txtIngresoValor.Size = new Size(353, 33);
            txtIngresoValor.TabIndex = 2;
            txtIngresoValor.TextAlign = HorizontalAlignment.Right;
            txtIngresoValor.TextChanged += txtIngresoValor_TextChanged;
            txtIngresoValor.KeyPress += txtIngresoValor_KeyPress;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(168, 105, 53);
            btnCancelar.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(88, 315);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(143, 49);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAgregarActividad
            // 
            btnAgregarActividad.BackColor = Color.FromArgb(58, 152, 146);
            btnAgregarActividad.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnAgregarActividad.ForeColor = Color.White;
            btnAgregarActividad.Location = new Point(248, 315);
            btnAgregarActividad.Name = "btnAgregarActividad";
            btnAgregarActividad.Size = new Size(143, 49);
            btnAgregarActividad.TabIndex = 3;
            btnAgregarActividad.Text = "AGREGAR";
            btnAgregarActividad.UseVisualStyleBackColor = false;
            btnAgregarActividad.Click += btnAgregarActividad_Click;
            // 
            // dgvActividades
            // 
            dgvActividades.AllowUserToAddRows = false;
            dgvActividades.BackgroundColor = SystemColors.Control;
            dgvActividades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvActividades.Location = new Point(471, 83);
            dgvActividades.Margin = new Padding(3, 4, 3, 4);
            dgvActividades.Name = "dgvActividades";
            dgvActividades.ReadOnly = true;
            dgvActividades.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Sunken;
            dgvActividades.RowHeadersWidth = 51;
            dgvActividades.RowTemplate.Height = 25;
            dgvActividades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActividades.Size = new Size(401, 281);
            dgvActividades.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(471, 55);
            label1.Name = "label1";
            label1.Size = new Size(231, 25);
            label1.TabIndex = 7;
            label1.Text = "Actividades Activas";
            // 
            // FormAltaActividades
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveBorder;
            ClientSize = new Size(920, 437);
            Controls.Add(label1);
            Controls.Add(dgvActividades);
            Controls.Add(btnAgregarActividad);
            Controls.Add(btnCancelar);
            Controls.Add(txtIngresoValor);
            Controls.Add(txtDescripcionActividad);
            Controls.Add(label2);
            Controls.Add(labelIngreseDescripcionActividad);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormAltaActividades";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Alta de actividades";
            Load += FormAltaActividades_Load;
            ((System.ComponentModel.ISupportInitialize)dgvActividades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelIngreseDescripcionActividad;
        private Label label2;
        private TextBox txtDescripcionActividad;
        private TextBox txtIngresoValor;
        private Button btnCancelar;
        private Button btnAgregarActividad;
        private DataGridView dgvActividades;
        private Label label1;
    }
}