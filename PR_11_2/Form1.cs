using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_11_2
{
    public partial class Form1 : Form
    {
        treygolnik[] r = new treygolnik[4];

        public Form1()
        {
            InitializeComponent();

       
            for (int i = 0; i < 4; i++)
            {
                r[i] = new treygolnik(i * 50, i * 40, 40, 30);
                listBox1.Items.Add($"Объект {i + 1}: X={r[i].X}, Y={r[i].Y}");
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            r[0].X += 5;
            r[0].Y += 5;
            listBox1.Items[0] = $"Объект 1: X={r[0].X}, Y={r[0].Y}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            r[1].Width += 10;
            r[1].Height += 10;
            MessageBox.Show($"Новый размер: {r[1].Width}x{r[1].Height}");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var u = treygolnik.GetBig(r[2], r[3]);
            MessageBox.Show($"Общий: X={u.X}, Y={u.Y}, W={u.Width}, H={u.Height}");
        }

 
        private void button4_Click(object sender, EventArgs e)
        {
            var i = treygolnik.GetSmall(r[0], r[1]);
            if (i != null)
            {
                MessageBox.Show($"Пересечение: X={i.X}, Y={i.Y}");
            }

            else
            {
                MessageBox.Show("Нет пересечения");
            }
                
        }
    }

    
   
}
