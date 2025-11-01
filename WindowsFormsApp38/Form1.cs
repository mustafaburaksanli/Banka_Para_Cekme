using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp38
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnparacek_Click(object sender, EventArgs e)
        {  
            lstatm.Items.Clear();
            int l200 = 5, l100 = 10, l50 = 20, l20 = 50, l10 = 100;
            int ikiyuz = 0, yuzluk = 0, elli = 0, yirmi = 0, on = 0, cekilenpara;
            cekilenpara=Convert.ToInt32(textBox1.Text);
            if(cekilenpara>5000)
            {
                MessageBox.Show("Lütfen 5000TL üzerinde bir tutar girmeyiniz.");
                return;
            }

            if(cekilenpara%10!=0)
            {
                MessageBox.Show("Lütfen 10 tl ve katları şeklinde bir tutar giriniz." );
                return;
            }

            while(cekilenpara!=0)
            {
                if (cekilenpara >= 200 && l200>0)
                {
                    
                    cekilenpara = cekilenpara - 200;
                    ikiyuz++;
                    l200--;
    

                }
                else if (cekilenpara >=100 && l100 > 0)
                {
                    cekilenpara=cekilenpara - 100;
                    yuzluk++;
                    l100--;
                }
                else if(cekilenpara >= 50 && l50 > 0)
                {
                    cekilenpara = cekilenpara - 50;
                    elli++;
                    l50--;

                }
                else if(cekilenpara>= 20 && l20 > 0)
                {
                    cekilenpara = cekilenpara - 20;
                    yirmi++;
                    l20--;
                }
                else if(cekilenpara>= 10 && l10 > 0)
                {
                    cekilenpara=cekilenpara - 10;
                    on++;
                    l10--;
                }
            }
            if(ikiyuz>0)
            {
            lstatm.Items.Add(ikiyuz + " " + "Tane 200TL");
            }
            if (yuzluk > 0)
            {
            lstatm.Items.Add(yuzluk + " " + "Tane 100TL");
            }
            if (elli > 0)
            {
            lstatm.Items.Add(elli + " " + "Tane 50TL");
            }
            if (yirmi > 0)
            {
            lstatm.Items.Add(yirmi + " " + "Tane 20TL");

            }
            if (on > 0)
            {
            lstatm.Items.Add(on + " " + "Tane 10TL");
            }







        }
    }
}
