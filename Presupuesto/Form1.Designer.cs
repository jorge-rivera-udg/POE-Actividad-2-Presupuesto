/**
 * RIVERA ANDRADE JORGE
 */
namespace Presupuesto
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtSalones = new System.Windows.Forms.TextBox();
            this.btnCalcularPresupuesto = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblsuperficieTotal = new System.Windows.Forms.Label();
            this.lblCajasPiso = new System.Windows.Forms.Label();
            this.lblCajasPisoTotal = new System.Windows.Forms.Label();
            this.lblSacos = new System.Windows.Forms.Label();
            this.lblSacosTotal = new System.Windows.Forms.Label();
            this.lblCostoMaterial = new System.Windows.Forms.Label();
            this.lblManoObra = new System.Windows.Forms.Label();
            this.lblCostoTotal = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtFrenteSalon = new System.Windows.Forms.TextBox();
            this.txtFondoSalon = new System.Windows.Forms.TextBox();
            this.txtSupCaja = new System.Windows.Forms.TextBox();
            this.txtPrecioCaja = new System.Windows.Forms.TextBox();
            this.txtSuperficioSaco = new System.Windows.Forms.TextBox();
            this.txtPrecioSaco = new System.Windows.Forms.TextBox();
            this.txtPrecioManoObra = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "No de salones:";
            // 
            // txtSalones
            // 
            this.txtSalones.Location = new System.Drawing.Point(199, 32);
            this.txtSalones.Name = "txtSalones";
            this.txtSalones.Size = new System.Drawing.Size(100, 20);
            this.txtSalones.TabIndex = 1;
            // 
            // btnCalcularPresupuesto
            // 
            this.btnCalcularPresupuesto.Location = new System.Drawing.Point(34, 256);
            this.btnCalcularPresupuesto.Name = "btnCalcularPresupuesto";
            this.btnCalcularPresupuesto.Size = new System.Drawing.Size(326, 23);
            this.btnCalcularPresupuesto.TabIndex = 100;
            this.btnCalcularPresupuesto.Text = "Calcular presupuesto";
            this.btnCalcularPresupuesto.UseVisualStyleBackColor = true;
            this.btnCalcularPresupuesto.Click += new System.EventHandler(this.btnCaclularPresupuesto_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 435);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 13);
            this.label2.TabIndex = 99;
            this.label2.Text = "Costo Material";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(31, 297);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 98;
            this.label3.Text = "Superficie total:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 322);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 97;
            this.label4.Text = "Cajas de piso:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 379);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 13);
            this.label5.TabIndex = 96;
            this.label5.Text = "Sacos de pega azulejo:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 350);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 13);
            this.label6.TabIndex = 95;
            this.label6.Text = "Costo cajas de piso:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 408);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(143, 13);
            this.label7.TabIndex = 94;
            this.label7.Text = "Costo cajas de pega azulejo:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 459);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 13);
            this.label8.TabIndex = 93;
            this.label8.Text = "Costo mano de obra:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(31, 490);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(109, 18);
            this.label9.TabIndex = 92;
            this.label9.Text = "Costo total:";
            // 
            // lblsuperficieTotal
            // 
            this.lblsuperficieTotal.AutoSize = true;
            this.lblsuperficieTotal.Location = new System.Drawing.Point(218, 297);
            this.lblsuperficieTotal.Name = "lblsuperficieTotal";
            this.lblsuperficieTotal.Size = new System.Drawing.Size(0, 13);
            this.lblsuperficieTotal.TabIndex = 91;
            this.lblsuperficieTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCajasPiso
            // 
            this.lblCajasPiso.AutoSize = true;
            this.lblCajasPiso.Location = new System.Drawing.Point(218, 322);
            this.lblCajasPiso.Name = "lblCajasPiso";
            this.lblCajasPiso.Size = new System.Drawing.Size(0, 13);
            this.lblCajasPiso.TabIndex = 90;
            this.lblCajasPiso.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCajasPisoTotal
            // 
            this.lblCajasPisoTotal.AutoSize = true;
            this.lblCajasPisoTotal.Location = new System.Drawing.Point(218, 350);
            this.lblCajasPisoTotal.Name = "lblCajasPisoTotal";
            this.lblCajasPisoTotal.Size = new System.Drawing.Size(0, 13);
            this.lblCajasPisoTotal.TabIndex = 13;
            this.lblCajasPisoTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSacos
            // 
            this.lblSacos.AutoSize = true;
            this.lblSacos.Location = new System.Drawing.Point(218, 379);
            this.lblSacos.Name = "lblSacos";
            this.lblSacos.Size = new System.Drawing.Size(0, 13);
            this.lblSacos.TabIndex = 14;
            this.lblSacos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSacosTotal
            // 
            this.lblSacosTotal.AutoSize = true;
            this.lblSacosTotal.Location = new System.Drawing.Point(218, 408);
            this.lblSacosTotal.Name = "lblSacosTotal";
            this.lblSacosTotal.Size = new System.Drawing.Size(0, 13);
            this.lblSacosTotal.TabIndex = 15;
            this.lblSacosTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCostoMaterial
            // 
            this.lblCostoMaterial.AutoSize = true;
            this.lblCostoMaterial.Location = new System.Drawing.Point(218, 435);
            this.lblCostoMaterial.Name = "lblCostoMaterial";
            this.lblCostoMaterial.Size = new System.Drawing.Size(0, 13);
            this.lblCostoMaterial.TabIndex = 16;
            this.lblCostoMaterial.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblManoObra
            // 
            this.lblManoObra.AutoSize = true;
            this.lblManoObra.Location = new System.Drawing.Point(218, 459);
            this.lblManoObra.Name = "lblManoObra";
            this.lblManoObra.Size = new System.Drawing.Size(0, 13);
            this.lblManoObra.TabIndex = 17;
            this.lblManoObra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCostoTotal
            // 
            this.lblCostoTotal.AutoSize = true;
            this.lblCostoTotal.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostoTotal.Location = new System.Drawing.Point(218, 490);
            this.lblCostoTotal.Name = "lblCostoTotal";
            this.lblCostoTotal.Size = new System.Drawing.Size(0, 18);
            this.lblCostoTotal.TabIndex = 18;
            this.lblCostoTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(31, 165);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 13);
            this.label10.TabIndex = 19;
            this.label10.Text = "Superficie saco";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(31, 61);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 13);
            this.label11.TabIndex = 20;
            this.label11.Text = "Frente salon";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(31, 87);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(65, 13);
            this.label12.TabIndex = 21;
            this.label12.Text = "Fondo salon";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(31, 113);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(85, 13);
            this.label13.TabIndex = 22;
            this.label13.Text = "Superficie / caja";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(31, 139);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(67, 13);
            this.label14.TabIndex = 23;
            this.label14.Text = "PU caja piso";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(31, 191);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(111, 13);
            this.label15.TabIndex = 24;
            this.label15.Text = "PU saco pega azulejo";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(31, 217);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(91, 13);
            this.label16.TabIndex = 25;
            this.label16.Text = "PU Mano de obra";
            // 
            // txtFrenteSalon
            // 
            this.txtFrenteSalon.Location = new System.Drawing.Point(199, 58);
            this.txtFrenteSalon.Name = "txtFrenteSalon";
            this.txtFrenteSalon.Size = new System.Drawing.Size(100, 20);
            this.txtFrenteSalon.TabIndex = 2;
            // 
            // txtFondoSalon
            // 
            this.txtFondoSalon.Location = new System.Drawing.Point(199, 84);
            this.txtFondoSalon.Name = "txtFondoSalon";
            this.txtFondoSalon.Size = new System.Drawing.Size(100, 20);
            this.txtFondoSalon.TabIndex = 3;
            // 
            // txtSupCaja
            // 
            this.txtSupCaja.Location = new System.Drawing.Point(199, 110);
            this.txtSupCaja.Name = "txtSupCaja";
            this.txtSupCaja.Size = new System.Drawing.Size(100, 20);
            this.txtSupCaja.TabIndex = 4;
            // 
            // txtPrecioCaja
            // 
            this.txtPrecioCaja.Location = new System.Drawing.Point(199, 136);
            this.txtPrecioCaja.Name = "txtPrecioCaja";
            this.txtPrecioCaja.Size = new System.Drawing.Size(100, 20);
            this.txtPrecioCaja.TabIndex = 5;
            // 
            // txtSuperficioSaco
            // 
            this.txtSuperficioSaco.Location = new System.Drawing.Point(199, 162);
            this.txtSuperficioSaco.Name = "txtSuperficioSaco";
            this.txtSuperficioSaco.Size = new System.Drawing.Size(100, 20);
            this.txtSuperficioSaco.TabIndex = 6;
            // 
            // txtPrecioSaco
            // 
            this.txtPrecioSaco.Location = new System.Drawing.Point(199, 188);
            this.txtPrecioSaco.Name = "txtPrecioSaco";
            this.txtPrecioSaco.Size = new System.Drawing.Size(100, 20);
            this.txtPrecioSaco.TabIndex = 7;
            // 
            // txtPrecioManoObra
            // 
            this.txtPrecioManoObra.Location = new System.Drawing.Point(199, 214);
            this.txtPrecioManoObra.Name = "txtPrecioManoObra";
            this.txtPrecioManoObra.Size = new System.Drawing.Size(100, 20);
            this.txtPrecioManoObra.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 537);
            this.Controls.Add(this.txtPrecioManoObra);
            this.Controls.Add(this.txtPrecioSaco);
            this.Controls.Add(this.txtSuperficioSaco);
            this.Controls.Add(this.txtPrecioCaja);
            this.Controls.Add(this.txtSupCaja);
            this.Controls.Add(this.txtFondoSalon);
            this.Controls.Add(this.txtFrenteSalon);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lblCostoTotal);
            this.Controls.Add(this.lblManoObra);
            this.Controls.Add(this.lblCostoMaterial);
            this.Controls.Add(this.lblSacosTotal);
            this.Controls.Add(this.lblSacos);
            this.Controls.Add(this.lblCajasPisoTotal);
            this.Controls.Add(this.lblCajasPiso);
            this.Controls.Add(this.lblsuperficieTotal);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCalcularPresupuesto);
            this.Controls.Add(this.txtSalones);
            this.Controls.Add(this.label1);
            this.Name = "Presupuesto";
            this.Text = "Presupuesto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSalones;
        private System.Windows.Forms.Button btnCalcularPresupuesto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblsuperficieTotal;
        private System.Windows.Forms.Label lblCajasPiso;
        private System.Windows.Forms.Label lblCajasPisoTotal;
        private System.Windows.Forms.Label lblSacos;
        private System.Windows.Forms.Label lblSacosTotal;
        private System.Windows.Forms.Label lblCostoMaterial;
        private System.Windows.Forms.Label lblManoObra;
        private System.Windows.Forms.Label lblCostoTotal;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtFrenteSalon;
        private System.Windows.Forms.TextBox txtFondoSalon;
        private System.Windows.Forms.TextBox txtSupCaja;
        private System.Windows.Forms.TextBox txtPrecioCaja;
        private System.Windows.Forms.TextBox txtSuperficioSaco;
        private System.Windows.Forms.TextBox txtPrecioSaco;
        private System.Windows.Forms.TextBox txtPrecioManoObra;
    }
}

