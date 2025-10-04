using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace WebView2App
{
    public partial class Form1 : Form
    {
        private WebView2 webView;
        private Panel buttonPanel;

        public Form1()
        {
            // 先调用InitializeComponent来创建基础窗体
            InitializeComponent();

            // 然后初始化我们的控件
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            try
            {
                // 创建按钮面板
                CreateButtonPanel();

                // 创建并配置WebView2控件
                webView = new WebView2
                {
                    Location = new Point(0, 60),
                    Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 60),
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
                };

                this.Controls.Add(webView);
                webView.BringToFront();

                // 显示初始化消息
                this.Text = "Leon服务 - 正在初始化 WebView2...";

                // 初始化WebView2环境
                var environment = await CoreWebView2Environment.CreateAsync();
                await webView.EnsureCoreWebView2Async(environment);

                // 配置WebView2设置
                if (webView.CoreWebView2 != null)
                {
                    webView.CoreWebView2.Settings.IsScriptEnabled = true;
                    webView.CoreWebView2.Settings.AreDevToolsEnabled = true;
                    webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

                    // 加载初始页面
                    webView.CoreWebView2.Navigate("https://www.bing.com");

                    // 订阅事件
                    webView.NavigationCompleted += WebView_NavigationCompleted;
                }

                this.Text = "Leon服务 - 就绪";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2初始化失败: {ex.Message}\n\n" +
                    "解决方案：\n" +
                    "1. 确保已安装WebView2运行时\n" +
                    "2. 或安装包含WebView2的Microsoft Edge浏览器\n" +
                    "3. 下载地址：https://developer.microsoft.com/zh-cn/microsoft-edge/webview2/",
                    "初始化错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateButtonPanel()
        {
            buttonPanel = new Panel
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.LightGray
            };

            // 定义网站列表
            string[] sites = {
                "线路图", "http://mtrrm.jjmm.ink/",
                "平面图", "http://leonmmcoset.jjxmm.win:8001",
                "登陆系统", "http://skin.jjmm.ink/",
                "官网", "https://leonmmcoset.github.io/vitepress/teach/mtr7180.html",
                "LeonAPP","https://app.jjmm.ink/",
                "LeonAPP(备用）","http://leonmmcoset.jjxmm.win:8010/index.php",
                "LeonGit","http://leonmmcoset.jjxmm.win:2000/",
            };

            // 创建按钮
            for (int i = 0; i < sites.Length; i += 2)
            {
                Button btn = new Button
                {
                    Text = sites[i],
                    Size = new Size(100, 30),
                    Location = new Point(10 + (i / 2) * 110, 15),
                    Tag = sites[i + 1],
                    BackColor = Color.FromArgb(0, 120, 215),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += SiteButton_Click;
                buttonPanel.Controls.Add(btn);
            }

            this.Controls.Add(buttonPanel);
        }

        private void SiteButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag != null && webView?.CoreWebView2 != null)
            {
                string url = btn.Tag.ToString();
                webView.CoreWebView2.Navigate(url);
            }
        }

        private void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            // 安全地更新UI
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    this.Text = $"Leon服务 - {webView.CoreWebView2?.DocumentTitle ?? "未知页面"}";
                }));
            }
            else
            {
                this.Text = $"Leon服务 - {webView.CoreWebView2?.DocumentTitle ?? "未知页面"}";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            webView?.Dispose();
            base.OnFormClosing(e);
        }
    }
}