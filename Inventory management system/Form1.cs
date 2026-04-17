using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public class Form1 : Form
    {
        // ===== PRODUCT CLASS =====
        public class Product
        {
            public string Name { get; set; } = "";
            public double Price { get; set; }
            public int Quantity { get; set; }
        }

        // ===== DATA =====
        private List<Product> products = new List<Product>();
        private int selectedIndex = -1;

        // ===== CONTROLS =====
        private TextBox txtName = new TextBox();
        private TextBox txtPrice = new TextBox();
        private TextBox txtQuantity = new TextBox();
        private DataGridView dgv = new DataGridView();

        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnDelete = new Button();
        private Button btnClear = new Button();

        // ===== CONSTRUCTOR =====
        public Form1()
        {
            CreateUI();
        }

        // ===== UI =====
        private void CreateUI()
        {
            this.Text = "Inventory Management System";
            this.Size = new Size(800, 500);

            Label title = new Label()
            {
                Text = "Inventory Management System",
                Font = new Font("Arial", 16, FontStyle.Bold),
                Location = new Point(200, 10),
                AutoSize = true
            };

            Label lblName = new Label() { Text = "Product Name", Location = new Point(50, 70) };
            Label lblPrice = new Label() { Text = "Price", Location = new Point(50, 110) };
            Label lblQuantity = new Label() { Text = "Quantity", Location = new Point(50, 150) };

            txtName.Location = new Point(150, 70);
            txtPrice.Location = new Point(150, 110);
            txtQuantity.Location = new Point(150, 150);

            btnAdd.Text = "Add";
            btnAdd.Location = new Point(50, 200);

            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(130, 200);

            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(230, 200);

            btnClear.Text = "Clear";
            btnClear.Location = new Point(330, 200);

            dgv.Location = new Point(50, 250);
            dgv.Size = new Size(700, 180);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ===== ADD CONTROLS =====
            this.Controls.Add(title);
            this.Controls.Add(lblName);
            this.Controls.Add(lblPrice);
            this.Controls.Add(lblQuantity);

            this.Controls.Add(txtName);
            this.Controls.Add(txtPrice);
            this.Controls.Add(txtQuantity);

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClear);

            this.Controls.Add(dgv);

            // ===== EVENTS =====
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            dgv.CellClick += Dgv_CellClick;
        }

        // ===== ADD =====
        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (txtName.Text == "" || txtPrice.Text == "" || txtQuantity.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            Product p = new Product()
            {
                Name = txtName.Text,
                Price = Convert.ToDouble(txtPrice.Text),
                Quantity = Convert.ToInt32(txtQuantity.Text)
            };

            products.Add(p);
            RefreshGrid();
            ClearFields();
        }

        // ===== UPDATE =====
        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedIndex >= 0)
            {
                products[selectedIndex].Name = txtName.Text;
                products[selectedIndex].Price = Convert.ToDouble(txtPrice.Text);
                products[selectedIndex].Quantity = Convert.ToInt32(txtQuantity.Text);

                RefreshGrid();
                ClearFields();
            }
        }

        // ===== DELETE =====
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedIndex >= 0)
            {
                products.RemoveAt(selectedIndex);
                RefreshGrid();
                ClearFields();
            }
        }

        // ===== CLEAR =====
        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        // ===== GRID CLICK =====
        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedIndex = e.RowIndex;

                txtName.Text = products[selectedIndex].Name;
                txtPrice.Text = products[selectedIndex].Price.ToString();
                txtQuantity.Text = products[selectedIndex].Quantity.ToString();
            }
        }

        // ===== HELPERS =====
        private void RefreshGrid()
        {
            dgv.DataSource = null;
            dgv.DataSource = products;
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            selectedIndex = -1;
        }
    }
}