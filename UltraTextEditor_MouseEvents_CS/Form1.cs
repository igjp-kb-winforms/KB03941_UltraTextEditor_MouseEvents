using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraTextEditor_MouseEvents_CS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ultraTextEditor1_ControlAdded(object sender, ControlEventArgs e)
        {
            // イベントの登録
            e.Control.MouseDown += Control_MouseDown;
            e.Control.MouseUp += Control_MouseUp;
            e.Control.Click += Control_Click;
            e.Control.DoubleClick += Control_DoubleClick;
        }

        private void ultraTextEditor1_ControlRemoved(object sender, ControlEventArgs e)
        {
            // イベントの登録解除
            e.Control.MouseDown -= Control_MouseDown;
            e.Control.MouseUp -= Control_MouseUp;
            e.Control.Click -= Control_Click;
            e.Control.DoubleClick -= Control_DoubleClick;
        }
        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            //処理を実装
            Debug.WriteLine(e.Button);
        }

        private void Control_MouseUp(object sender, MouseEventArgs e)
        {
            //処理を実装
        }

        private void Control_Click(object sender, EventArgs e)
        {
            //処理を実装
        }

        private void Control_DoubleClick(object sender, EventArgs e)
        {
            //処理を実装
        }
    }
}
