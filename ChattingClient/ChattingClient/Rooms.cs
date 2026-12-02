using Google.Protobuf.WellKnownTypes;
using MineSearch;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1;

namespace ChattingClient
{
    public partial class Rooms : Form
    {
        //ClientSocket client = new();
        string name = "";
        Dictionary<int, FormChat> formChats = new();
        ClientSocket client;
        public Rooms()
        {
            InitializeComponent();
        }

        private void BtnRoom1_Click(object sender, EventArgs e)
        {
            if (formChats.Keys.Contains(1))
            {
                formChats[1].Focus();
                return;
            }
            LoadChatData(1);
            FormChat formChat = new(client, name, 1);
            formChat.setCloseEvent(new Action(() => closechat(1)));
            formChats.Add(1, formChat);
            formChat.Show();
        }

        public void closechat(int num)
        {
            formChats.Remove(num);
        }

        private void BtnRoom2_Click(object sender, EventArgs e)
        {
            if (formChats.Keys.Contains(2))
            {
                formChats[2].Focus();
                return;
            }
            LoadChatData(2);
            FormChat formChat = new(client, name, 2);
            formChat.setCloseEvent(new Action(() => closechat(2)));
            formChats.Add(2, formChat);
            formChat.Show();
            
        }

        private void BtnRoom3_Click(object sender, EventArgs e)
        {
            if (formChats.Keys.Contains(3))
            {
                formChats[3].Focus();
                return;
            }
            LoadChatData(3);
            FormChat formChat = new(client, name, 3);
            formChat.setCloseEvent(new Action(() => closechat(3)));
            formChats.Add(3, formChat);
            formChat.Show();
            
        }

        private void Rooms_Load(object sender, EventArgs e)
        {
            client = new();
            Login login = new();
            login.ShowDialog();
            name = login.getName();
            lblName.Text = name;
            client.start();
            Thread t1 = new Thread(new ThreadStart(() => client.work())); //여기있는 클라이언트 start 지워야 함
            t1.IsBackground = true;
            t1.Start();
        }


        //public async void LoadChatData(int roomNumber, Action<string> action)
        //{
        //    client.socksend($"/load {roomNumber}");


        //    string s = null;
        //    action(s);
        //}


        public async void LoadChatData(int roomNumber)
        {
            client.socksend($"/load {roomNumber}");
        }

        public void LoadChatData_finish(string command, string data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => LoadChatData_finish(command, data)));
                return;
            }
            //
            //
            if (command == "/load")
            {
                int chatnum = int.Parse(data.Split(" ")[0]);
                FormChat fc = formChats[chatnum];
                fc.loadChatdata_room(data);
            }
            else if (command == "/tell")
            {
                int chatnum = int.Parse(data.Split(" ")[0]);
                FormChat fc = formChats[chatnum];
                fc.TellMessages(data);
            }

            //formChats.Add(3, formBase);
            //action(s);
        }
    }
}
