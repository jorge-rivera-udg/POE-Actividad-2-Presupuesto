/**
 * RIVERA ANDRADE JORGE
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presupuesto
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCaclularPresupuesto_Click(object sender, EventArgs e)
        {
            CalcularPresupuesto();
        }

        private double CalcularPresupuesto()
        {
            int manoObra = ConversionUtils.StringToInt(txtPrecioManoObra.Text);
            int costoSaco = ConversionUtils.StringToInt(txtPrecioSaco.Text);
            int costoCaja = ConversionUtils.StringToInt(txtPrecioCaja.Text);
            int rendimientoSaco = ConversionUtils.StringToInt(txtSuperficioSaco.Text);
            int rendimientoCaja = ConversionUtils.StringToInt(txtSupCaja.Text);
            int medidaSalonFrente = ConversionUtils.StringToInt(txtFrenteSalon.Text);
            int medidaSalonFondo = ConversionUtils.StringToInt(txtFondoSalon.Text);
            double salones = ConversionUtils.StringToDouble(txtSalones.Text);
            double superficieTotal = salones * (medidaSalonFrente * medidaSalonFondo) * 1.0;
            double numeroCajas = Math.Ceiling(superficieTotal / rendimientoCaja);
            double numeroSacos = Math.Ceiling(superficieTotal / rendimientoSaco);
            double manoDeObraTotal = superficieTotal * manoObra;
            double costoCajasTotal = numeroCajas * costoCaja;
            double costoSacosTotal = numeroSacos * costoSaco;
            double costoMaterialTotal = costoCajasTotal + costoSacosTotal;
            double costoTotal = manoDeObraTotal + costoMaterialTotal;
            lblsuperficieTotal.Text = superficieTotal.ToString();
            lblCajasPiso.Text = numeroCajas.ToString();
            lblCajasPisoTotal.Text = costoCajasTotal.ToString();
            lblSacos.Text = numeroSacos.ToString();
            lblSacosTotal.Text = costoSacosTotal.ToString();
            lblCostoMaterial.Text = costoMaterialTotal.ToString();
            lblManoObra.Text = manoDeObraTotal.ToString();
            lblCostoTotal.Text = costoTotal.ToString();
            return costoTotal;
        }
    }
}
