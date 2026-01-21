namespace _123p
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.sig = new System.Windows.Forms.Button();
            this.id = new System.Windows.Forms.TextBox();
            this.pass = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("케리스 케듀체 B", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(264, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(284, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "로그인을 성공하라";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // sig
            // 
            this.sig.Font = new System.Drawing.Font("케리스 케듀체 Line", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.sig.Location = new System.Drawing.Point(319, 267);
            this.sig.Name = "sig";
            this.sig.Size = new System.Drawing.Size(164, 44);
            this.sig.TabIndex = 1;
            this.sig.Text = "S2";
            this.sig.UseVisualStyleBackColor = true;
            this.sig.Click += new System.EventHandler(this.sig_Click);
            // 
            // id
            // 
            this.id.Font = new System.Drawing.Font("케리스 케듀체 B", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.id.Location = new System.Drawing.Point(203, 144);
            this.id.Name = "id";
            this.id.Size = new System.Drawing.Size(400, 50);
            this.id.TabIndex = 2;
            this.id.Text = "제일 멍청한 건?";
            this.id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pass
            // 
            this.pass.Font = new System.Drawing.Font("케리스 케듀체 B", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.pass.Location = new System.Drawing.Point(203, 200);
            this.pass.Name = "pass";
            this.pass.Size = new System.Drawing.Size(400, 50);
            this.pass.TabIndex = 3;
            this.pass.Text = "제일 똑똑한 건?";
            this.pass.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.pass.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pass);
            this.Controls.Add(this.id);
            this.Controls.Add(this.sig);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button sig;
        private System.Windows.Forms.TextBox id;
        private System.Windows.Forms.TextBox pass;
    }
}

