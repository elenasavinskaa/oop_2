using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    partial class FormLocomotive
    {
        /// <summary>
        /// Обязательная переменная конструктора
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождение используемых ресурсов
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, созданный конструктором форм Windows

        /// <summary>
        /// Метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода в редакторе кода
        /// </summary>
        private void InitializeComponent()
        {
            pictureBoxLocomotive = new PictureBox();
            buttonCreate = new Button();
            buttonLeft = new Button();
            buttonUp = new Button();
            buttonDown = new Button();
            buttonRight = new Button();
            buttonCheckBorders = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocomotive).BeginInit();
            SuspendLayout();

            pictureBoxLocomotive.Dock = DockStyle.Fill;
            pictureBoxLocomotive.Location = new Point(0, 0);
            pictureBoxLocomotive.Margin = new Padding(3, 4, 3, 4);
            pictureBoxLocomotive.Name = "pictureBoxLocomotive";
            pictureBoxLocomotive.Size = new Size(1055, 796);
            pictureBoxLocomotive.TabIndex = 0;
            pictureBoxLocomotive.TabStop = false;

            buttonCreate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCreate.Location = new Point(14, 749);
            buttonCreate.Margin = new Padding(3, 4, 3, 4);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(86, 31);
            buttonCreate.TabIndex = 1;
            buttonCreate.Text = "Создать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
 
            buttonLeft.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLeft.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            buttonLeft.Location = new Point(899, 733);
            buttonLeft.Margin = new Padding(3, 4, 3, 4);
            buttonLeft.Name = "buttonLeft";
            buttonLeft.Size = new Size(40, 47);
            buttonLeft.TabIndex = 2;
            buttonLeft.Text = "←";
            buttonLeft.UseVisualStyleBackColor = true;
            buttonLeft.Click += ButtonMove_Click;

            buttonUp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonUp.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            buttonUp.Location = new Point(946, 679);
            buttonUp.Margin = new Padding(3, 4, 3, 4);
            buttonUp.Name = "buttonUp";
            buttonUp.Size = new Size(40, 47);
            buttonUp.TabIndex = 3;
            buttonUp.Text = "↑";
            buttonUp.UseVisualStyleBackColor = true;
            buttonUp.Click += ButtonMove_Click;
 
            buttonDown.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonDown.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            buttonDown.Location = new Point(946, 733);
            buttonDown.Margin = new Padding(3, 4, 3, 4);
            buttonDown.Name = "buttonDown";
            buttonDown.Size = new Size(40, 47);
            buttonDown.TabIndex = 4;
            buttonDown.Text = "↓";
            buttonDown.UseVisualStyleBackColor = true;
            buttonDown.Click += ButtonMove_Click;
 
            buttonRight.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonRight.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            buttonRight.Location = new Point(993, 733);
            buttonRight.Margin = new Padding(3, 4, 3, 4);
            buttonRight.Name = "buttonRight";
            buttonRight.Size = new Size(40, 47);
            buttonRight.TabIndex = 5;
            buttonRight.Text = "→";
            buttonRight.UseVisualStyleBackColor = true;
            buttonRight.Click += ButtonMove_Click;
 
            buttonCheckBorders.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonCheckBorders.Location = new Point(14, 16);
            buttonCheckBorders.Margin = new Padding(3, 4, 3, 4);
            buttonCheckBorders.Name = "buttonCheckBorders";
            buttonCheckBorders.Size = new Size(147, 31);
            buttonCheckBorders.TabIndex = 6;
            buttonCheckBorders.Text = "Проверка границ";
            buttonCheckBorders.UseVisualStyleBackColor = true;
            buttonCheckBorders.Click += buttonCheckBorders_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 796);
            Controls.Add(buttonCheckBorders);
            Controls.Add(buttonRight);
            Controls.Add(buttonDown);
            Controls.Add(buttonUp);
            Controls.Add(buttonLeft);
            Controls.Add(buttonCreate);
            Controls.Add(pictureBoxLocomotive);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormLocomotive";
            Text = "Локомотив";
            ((System.ComponentModel.ISupportInitialize)pictureBoxLocomotive).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxLocomotive;
        private Button buttonCreate;
        private Button buttonLeft;
        private Button buttonUp;
        private Button buttonDown;
        private Button buttonRight;
        private Button buttonCheckBorders;
    }
}