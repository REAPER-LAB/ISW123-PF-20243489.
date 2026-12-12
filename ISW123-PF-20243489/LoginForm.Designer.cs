#nullable disable
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ISW123_PF_20243489;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitulo = new Label();
        lblUsuario = new Label();
        lblClave = new Label();
        txtUsuario = new TextBox();
        txtClave = new TextBox();
        btnEntrar = new Button();
        btnSalir = new Button();
        lblError = new Label();
        SuspendLayout();
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitulo.Location = new Point(20, 15);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(208, 21);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "Imprenta y Fotocopiadora";
        // 
        // lblUsuario
        // 
        lblUsuario.AutoSize = true;
        lblUsuario.Location = new Point(20, 58);
        lblUsuario.Name = "lblUsuario";
        lblUsuario.Size = new Size(50, 15);
        lblUsuario.TabIndex = 1;
        lblUsuario.Text = "Usuario:";
        // 
        // lblClave
        // 
        lblClave.AutoSize = true;
        lblClave.Location = new Point(20, 93);
        lblClave.Name = "lblClave";
        lblClave.Size = new Size(70, 15);
        lblClave.TabIndex = 2;
        lblClave.Text = "Contraseña:";
        // 
        // txtUsuario
        // 
        txtUsuario.Location = new Point(105, 55);
        txtUsuario.Name = "txtUsuario";
        txtUsuario.Size = new Size(185, 23);
        txtUsuario.TabIndex = 0;
        // 
        // txtClave
        // 
        txtClave.Location = new Point(105, 90);
        txtClave.MaxLength = 64;
        txtClave.Name = "txtClave";
        txtClave.Size = new Size(185, 23);
        txtClave.TabIndex = 1;
        txtClave.UseSystemPasswordChar = true;
        // 
        // btnEntrar
        // 
        btnEntrar.Location = new Point(115, 160);
        btnEntrar.Name = "btnEntrar";
        btnEntrar.Size = new Size(85, 28);
        btnEntrar.TabIndex = 2;
        btnEntrar.Text = "Entrar";
        // 
        // btnSalir
        // 
        btnSalir.DialogResult = DialogResult.Cancel;
        btnSalir.Location = new Point(205, 160);
        btnSalir.Name = "btnSalir";
        btnSalir.Size = new Size(85, 28);
        btnSalir.TabIndex = 3;
        btnSalir.Text = "Salir";
        // 
        // lblError
        // 
        lblError.ForeColor = Color.Firebrick;
        lblError.Location = new Point(20, 122);
        lblError.Name = "lblError";
        lblError.Size = new Size(270, 32);
        lblError.TabIndex = 3;
        // 
        // LoginForm
        // 
        AcceptButton = btnEntrar;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnSalir;
        ClientSize = new Size(314, 203);
        Controls.Add(lblTitulo);
        Controls.Add(lblUsuario);
        Controls.Add(lblClave);
        Controls.Add(txtUsuario);
        Controls.Add(txtClave);
        Controls.Add(lblError);
        Controls.Add(btnEntrar);
        Controls.Add(btnSalir);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Iniciar sesión";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitulo;
    private Label lblUsuario;
    private Label lblClave;
    private TextBox txtUsuario;
    private TextBox txtClave;
    private Button btnEntrar;
    private Button btnSalir;
    private Label lblError;
}