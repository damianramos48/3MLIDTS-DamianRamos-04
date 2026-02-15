namespace _3MLIDTS_DamianRamos_04
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblnombre = new System.Windows.Forms.Label();
            this.lblapellidos = new System.Windows.Forms.Label();
            this.lbltelefono = new System.Windows.Forms.Label();
            this.lblestatura = new System.Windows.Forms.Label();
            this.lbledad = new System.Windows.Forms.Label();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.txtapellidos = new System.Windows.Forms.TextBox();
            this.txttelefono = new System.Windows.Forms.TextBox();
            this.txtestatura = new System.Windows.Forms.TextBox();
            this.txtedad = new System.Windows.Forms.TextBox();
            this.gbgenero = new System.Windows.Forms.GroupBox();
            this.rbmujer = new System.Windows.Forms.RadioButton();
            this.rbhombre = new System.Windows.Forms.RadioButton();
            this.btnguardar = new System.Windows.Forms.Button();
            this.btncancelar = new System.Windows.Forms.Button();
            this.gbgenero.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblnombre
            // 
            this.lblnombre.AutoSize = true;
            this.lblnombre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblnombre.Location = new System.Drawing.Point(105, 124);
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Size = new System.Drawing.Size(47, 13);
            this.lblnombre.TabIndex = 0;
            this.lblnombre.Text = "Nombre:";
            // 
            // lblapellidos
            // 
            this.lblapellidos.AutoSize = true;
            this.lblapellidos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblapellidos.Location = new System.Drawing.Point(108, 157);
            this.lblapellidos.Name = "lblapellidos";
            this.lblapellidos.Size = new System.Drawing.Size(52, 13);
            this.lblapellidos.TabIndex = 1;
            this.lblapellidos.Text = "Apellidos:";
            // 
            // lbltelefono
            // 
            this.lbltelefono.AutoSize = true;
            this.lbltelefono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lbltelefono.Location = new System.Drawing.Point(108, 192);
            this.lbltelefono.Name = "lbltelefono";
            this.lbltelefono.Size = new System.Drawing.Size(52, 13);
            this.lbltelefono.TabIndex = 2;
            this.lbltelefono.Text = "Telefono:";
            // 
            // lblestatura
            // 
            this.lblestatura.AutoSize = true;
            this.lblestatura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblestatura.Location = new System.Drawing.Point(111, 229);
            this.lblestatura.Name = "lblestatura";
            this.lblestatura.Size = new System.Drawing.Size(49, 13);
            this.lblestatura.TabIndex = 3;
            this.lblestatura.Text = "Estatura:";
            // 
            // lbledad
            // 
            this.lbledad.AutoSize = true;
            this.lbledad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lbledad.Location = new System.Drawing.Point(117, 267);
            this.lbledad.Name = "lbledad";
            this.lbledad.Size = new System.Drawing.Size(35, 13);
            this.lbledad.TabIndex = 4;
            this.lbledad.Text = "Edad:";
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(163, 124);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(133, 20);
            this.txtnombre.TabIndex = 5;
            // 
            // txtapellidos
            // 
            this.txtapellidos.Location = new System.Drawing.Point(166, 157);
            this.txtapellidos.Name = "txtapellidos";
            this.txtapellidos.Size = new System.Drawing.Size(133, 20);
            this.txtapellidos.TabIndex = 6;
            // 
            // txttelefono
            // 
            this.txttelefono.Location = new System.Drawing.Point(166, 192);
            this.txttelefono.Name = "txttelefono";
            this.txttelefono.Size = new System.Drawing.Size(133, 20);
            this.txttelefono.TabIndex = 7;
            // 
            // txtestatura
            // 
            this.txtestatura.Location = new System.Drawing.Point(166, 229);
            this.txtestatura.Name = "txtestatura";
            this.txtestatura.Size = new System.Drawing.Size(133, 20);
            this.txtestatura.TabIndex = 8;
            // 
            // txtedad
            // 
            this.txtedad.Location = new System.Drawing.Point(166, 267);
            this.txtedad.Name = "txtedad";
            this.txtedad.Size = new System.Drawing.Size(133, 20);
            this.txtedad.TabIndex = 9;
            // 
            // gbgenero
            // 
            this.gbgenero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gbgenero.Controls.Add(this.rbmujer);
            this.gbgenero.Controls.Add(this.rbhombre);
            this.gbgenero.Location = new System.Drawing.Point(121, 305);
            this.gbgenero.Name = "gbgenero";
            this.gbgenero.Size = new System.Drawing.Size(203, 50);
            this.gbgenero.TabIndex = 10;
            this.gbgenero.TabStop = false;
            this.gbgenero.Text = "Genero";
            this.gbgenero.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // rbmujer
            // 
            this.rbmujer.AutoSize = true;
            this.rbmujer.Location = new System.Drawing.Point(127, 19);
            this.rbmujer.Name = "rbmujer";
            this.rbmujer.Size = new System.Drawing.Size(51, 17);
            this.rbmujer.TabIndex = 1;
            this.rbmujer.TabStop = true;
            this.rbmujer.Text = "Mujer";
            this.rbmujer.UseVisualStyleBackColor = true;
            // 
            // rbhombre
            // 
            this.rbhombre.AutoSize = true;
            this.rbhombre.Location = new System.Drawing.Point(6, 19);
            this.rbhombre.Name = "rbhombre";
            this.rbhombre.Size = new System.Drawing.Size(62, 17);
            this.rbhombre.TabIndex = 0;
            this.rbhombre.TabStop = true;
            this.rbhombre.Text = "Hombre";
            this.rbhombre.UseVisualStyleBackColor = true;
            // 
            // btnguardar
            // 
            this.btnguardar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnguardar.ForeColor = System.Drawing.Color.Purple;
            this.btnguardar.Location = new System.Drawing.Point(79, 370);
            this.btnguardar.Name = "btnguardar";
            this.btnguardar.Size = new System.Drawing.Size(120, 48);
            this.btnguardar.TabIndex = 11;
            this.btnguardar.Text = "GUARDAR";
            this.btnguardar.UseVisualStyleBackColor = false;
            this.btnguardar.Click += new System.EventHandler(this.btnguardar_Click);
            // 
            // btncancelar
            // 
            this.btncancelar.BackColor = System.Drawing.Color.SkyBlue;
            this.btncancelar.ForeColor = System.Drawing.Color.Red;
            this.btncancelar.Location = new System.Drawing.Point(224, 370);
            this.btncancelar.Name = "btncancelar";
            this.btncancelar.Size = new System.Drawing.Size(120, 48);
            this.btncancelar.TabIndex = 12;
            this.btncancelar.Text = "CANCELAR";
            this.btncancelar.UseVisualStyleBackColor = false;
            this.btncancelar.Click += new System.EventHandler(this.btncancelar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3MLIDTS_DamianRamos_04.Properties.Resources.Captura_de_pantalla_2026_02_09_115323;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(428, 502);
            this.Controls.Add(this.btncancelar);
            this.Controls.Add(this.btnguardar);
            this.Controls.Add(this.gbgenero);
            this.Controls.Add(this.txtedad);
            this.Controls.Add(this.txtestatura);
            this.Controls.Add(this.txttelefono);
            this.Controls.Add(this.txtapellidos);
            this.Controls.Add(this.txtnombre);
            this.Controls.Add(this.lbledad);
            this.Controls.Add(this.lblestatura);
            this.Controls.Add(this.lbltelefono);
            this.Controls.Add(this.lblapellidos);
            this.Controls.Add(this.lblnombre);
            this.DoubleBuffered = true;
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbgenero.ResumeLayout(false);
            this.gbgenero.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.Label lblapellidos;
        private System.Windows.Forms.Label lbltelefono;
        private System.Windows.Forms.Label lblestatura;
        private System.Windows.Forms.Label lbledad;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.TextBox txtapellidos;
        private System.Windows.Forms.TextBox txttelefono;
        private System.Windows.Forms.TextBox txtestatura;
        private System.Windows.Forms.TextBox txtedad;
        private System.Windows.Forms.GroupBox gbgenero;
        private System.Windows.Forms.RadioButton rbmujer;
        private System.Windows.Forms.RadioButton rbhombre;
        private System.Windows.Forms.Button btnguardar;
        private System.Windows.Forms.Button btncancelar;
    }
}

