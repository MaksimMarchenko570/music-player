using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using NAudio.Wave;
using System.Net.Http;
using Newtonsoft.Json;

namespace WinFormsApp7
{
    public partial class Form1 : Form
    {
        public int Favorite_tracks = 0;
        public int Total_tracks = 0;
        public int Total_Playlists = 0;

        private WaveOutEvent outputDevice;
        private AudioFileReader audioFile;
        private string Song = "";
        private int elapsedSeconds = 0;
        private bool isPlaying = false;

        private Dictionary<string, List<string>> playlists = new Dictionary<string, List<string>>();
        private string currentPlaylist = "";

        public Form1()
        {
            InitializeComponent();
            InitializeVolumeControl();
            //Menu();

            outputDevice = new WaveOutEvent();
            outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            pictureBox1.Cursor = Cursors.Hand;
            pictureBox1.Click += PictureBox1_Click;

            button6.Cursor = Cursors.Hand;
            button6.Click += Button6_Click;
            button1.Click += Button1_Click;
            button2.Click += StopMusic;
            button3.Click += Button3_Click;
            button4.Click += Button4_Click;
            button5.Click += Button5_Click;
            button7.Click += Button7_Click;
            button8.Click += Button8_Click;
            button9.Click += Button9_Click;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            comboBox2.SelectedIndexChanged += ComboBox2_SelectedIndexChanged;
        }

        private void Button8_Click(object sender, EventArgs e)
        {
            string playlistName = Microsoft.VisualBasic.Interaction.InputBox("Введите название нового плейлиста:", "Создать плейлист");

            if (!string.IsNullOrWhiteSpace(playlistName))
            {
                if (!playlists.ContainsKey(playlistName))
                {
                    playlists.Add(playlistName, new List<string>());
                    comboBox2.Items.Add(playlistName);
                    Total_Playlists++;
                    UpdateFavoriteTracks(Favorite_tracks, Total_tracks, Total_Playlists);
                }
                else
                {
                    MessageBox.Show("Плейлист с таким именем уже существует!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Button9_Click(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedItem != null && !string.IsNullOrEmpty(currentPlaylist))
            {
                string selectedSong = listBoxPlaylist.SelectedItem.ToString();
                foreach (var songPath in playlists[currentPlaylist])
                {
                    if (Path.GetFileNameWithoutExtension(songPath) == selectedSong)
                    {
                        Song = songPath;
                        volume(Song);
                        textBox4.Text = Path.GetFileNameWithoutExtension(Song);
                        progressBar1.Value = 0;
                        elapsedSeconds = 0;
                        textBox5.Text = "0 sec";
                        break;
                    }
                }
            }
        }

        private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem != null)
            {
                currentPlaylist = comboBox2.SelectedItem.ToString();
                UpdatePlaylistSongs();
            }
        }

        private void UpdatePlaylistSongs()
        {
            listBoxPlaylist.Items.Clear();

            if (playlists.ContainsKey(currentPlaylist))
            {
                foreach (var song in playlists[currentPlaylist])
                {
                    listBoxPlaylist.Items.Add(Path.GetFileNameWithoutExtension(song));
                }
            }
        }

        private void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            if (button7.ForeColor == Color.Orange && audioFile != null)
            {
                audioFile.CurrentTime = TimeSpan.Zero;
                outputDevice.Play();
            }
            else
            {
                isPlaying = false;
            }
        }

        private void InitializeVolumeControl()
        {
            trackBar1.Orientation = Orientation.Horizontal;
            trackBar1.Minimum = 0;
            trackBar1.Maximum = 100;
            trackBar1.Value = 80;
            trackBar1.TickStyle = TickStyle.None;
            trackBar1.BackColor = Color.Black;
            trackBar1.ForeColor = Color.Orange;
            trackBar1.Width = 84;
            trackBar1.Height = 45;
            trackBar1.Location = new Point(677, 362);
            trackBar1.Scroll += VolumeTrackBar_Scroll;
        }

        private void VolumeTrackBar_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                audioFile.Volume = trackBar1.Value / 100f;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isPlaying && audioFile != null)
            {
                elapsedSeconds++;
                if (progressBar1.Value < progressBar1.Maximum)
                {
                    progressBar1.Value++;
                }
                else
                {
                    progressBar1.Value = progressBar1.Minimum;
                }
                textBox8.Text = $"{elapsedSeconds} sec";
                if (audioFile != null && audioFile.TotalTime.TotalSeconds > 0)
                {
                    progressBar1.Value = (int)((audioFile.CurrentTime.TotalSeconds / audioFile.TotalTime.TotalSeconds) * 100);
                }
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (audioFile != null && outputDevice != null && isPlaying)
            {
                TimeSpan currentTime = audioFile.CurrentTime;
                TimeSpan newTime = currentTime - TimeSpan.FromSeconds(10);
                if (newTime < TimeSpan.Zero)
                {
                    newTime = TimeSpan.Zero;
                }
                audioFile.CurrentTime = newTime;
                if (audioFile.TotalTime.TotalSeconds > 0)
                {
                    progressBar1.Value = (int)((newTime.TotalSeconds / audioFile.TotalTime.TotalSeconds) * 100);
                    elapsedSeconds = (int)newTime.TotalSeconds;
                    textBox8.Text = $"{elapsedSeconds} sec";
                }
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            if (audioFile != null && outputDevice != null)
            {
                TimeSpan currentTime = audioFile.CurrentTime;
                TimeSpan newTime = currentTime + TimeSpan.FromSeconds(10);
                if (newTime > audioFile.TotalTime)
                {
                    newTime = audioFile.TotalTime;
                    if (button7.ForeColor == Color.Orange)
                    {
                        newTime = TimeSpan.Zero;
                    }
                }

                audioFile.CurrentTime = newTime;
                if (audioFile.TotalTime.TotalSeconds > 0)
                {
                    progressBar1.Value = (int)((newTime.TotalSeconds / audioFile.TotalTime.TotalSeconds) * 100);
                    elapsedSeconds = (int)newTime.TotalSeconds;
                    textBox8.Text = $"{elapsedSeconds} sec";
                }
                if (!isPlaying)
                {
                    outputDevice.Play();
                    isPlaying = true;
                    timer1.Start();
                }
            }
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Song))
            {
                MessageBox.Show("Сначала загрузите песню!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string songName = Path.GetFileNameWithoutExtension(Song);
            if (comboBox1.Items.Contains(songName))
            {
                MessageBox.Show("Эта песня уже в избранном!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            comboBox1.Items.Add(songName);
            Favorite_tracks++;
            UpdateFavoriteTracks(Favorite_tracks, Total_tracks, Total_Playlists);
            comboBox1.SelectedItem = songName;
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Song))
            {
                MessageBox.Show("Сначала загрузите песню!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(currentPlaylist))
            {
                MessageBox.Show("Сначала выберите плейлист!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string songPath = Song;
            string songName = Path.GetFileNameWithoutExtension(Song);

            if (playlists[currentPlaylist].Contains(songPath))
            {
                MessageBox.Show("Эта песня уже в плейлисте!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            playlists[currentPlaylist].Add(songPath);
            UpdatePlaylistSongs();
            comboBox1.SelectedItem = songName;
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Audio Files|*.mp3;*.wav;*.aiff";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                Song = dialog.FileName;
                volume(Song);
                Total_tracks++;
                UpdateFavoriteTracks(Favorite_tracks, Total_tracks, Total_Playlists);
                textBox4.Text = Path.GetFileNameWithoutExtension(Song);
                progressBar1.Value = 0;
                elapsedSeconds = 0;
                textBox5.Text = "0 sec";
            }
        }

        private void volume(string filePath)
        {
            if (audioFile != null)
            {
                audioFile.Dispose();
            }
            if (outputDevice != null)
            {
                outputDevice.Dispose();
                outputDevice = new WaveOutEvent();
                outputDevice.PlaybackStopped += OutputDevice_PlaybackStopped;
            }

            audioFile = new AudioFileReader(filePath);
            outputDevice.Init(audioFile);
            outputDevice.Play();
            isPlaying = true;
            timer1.Start();
            if (trackBar1 != null && audioFile != null)
            {
                audioFile.Volume = trackBar1.Value / 100f;
            }
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            if (button7.ForeColor == Color.Orange)
            {
                button7.ForeColor = Color.Gray;
            }
            else
            {
                button7.ForeColor = Color.Orange;
                button7.FlatAppearance.BorderSize = 0;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Новые элементы управления
            button8.Text = "Создать плейлист";
            button8.BackColor = Color.Black;
            button8.ForeColor = Color.Gray;
            button8.FlatStyle = FlatStyle.Flat;
            button8.FlatAppearance.BorderSize = 0;

            button9.Text = "Воспроизвести";
            button9.BackColor = Color.Black;
            button9.ForeColor = Color.Gray;
            button9.FlatStyle = FlatStyle.Flat;
            button9.FlatAppearance.BorderSize = 0;

            listBoxPlaylist.BackColor = Color.Black;
            listBoxPlaylist.ForeColor = Color.Orange;
            listBoxPlaylist.BorderStyle = BorderStyle.FixedSingle;

            // Оригинальные настройки
            button7.Text = "↻";
            button7.BackColor = Color.Black;
            button7.ForeColor = Color.Gray;
            button7.FlatStyle = FlatStyle.Flat;
            button7.FlatAppearance.BorderSize = 0;

            comboBox1.Text = "Like tracks";
            comboBox1.BackColor = Color.Black;
            comboBox1.ForeColor = Color.Orange;

            comboBox2.Text = "Playlist";
            comboBox2.BackColor = Color.Black;
            comboBox2.ForeColor = Color.Orange;

            button1.Text = "◀◀";
            button1.BackColor = Color.Black;
            button1.ForeColor = Color.Gray;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;

            button2.Text = "■";
            button2.BackColor = Color.Black;
            button2.ForeColor = Color.Gray;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;

            button3.Text = "▶▶";
            button3.BackColor = Color.Black;
            button3.ForeColor = Color.Gray;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;

            button4.Text = "Add in Favorite";
            button4.BackColor = Color.Black;
            button4.ForeColor = Color.Gray;
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 0;

            button5.Text = "Add in playlist";
            button5.BackColor = Color.Black;
            button5.ForeColor = Color.Gray;
            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;

            textBox4.BackColor = Color.Black;
            textBox4.ForeColor = Color.Orange;

            textBox5.BackColor = Color.Black;
            textBox5.ForeColor = Color.Orange;

            textBox8.BackColor = Color.Black;
            textBox8.ForeColor = Color.Gray;

            textBox6.BackColor = Color.Black;
            textBox6.ForeColor = Color.Orange;

            button6.Text = "Upload a song";
            button6.BackColor = Color.Black;
            button6.ForeColor = Color.Gray;
            button6.FlatStyle = FlatStyle.Flat;
            button6.FlatAppearance.BorderSize = 0;

            Knopki();
        }

        public void Knopki()
        {
            textBox1.Text = Favorite_tracks.ToString();
            textBox1.BackColor = Color.Black;
            textBox1.ForeColor = Color.Orange;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.ReadOnly = true;

            textBox2.Text = Total_tracks.ToString();
            textBox2.BackColor = Color.Black;
            textBox2.ForeColor = Color.Orange;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.TextAlign = HorizontalAlignment.Center;
            textBox2.ReadOnly = true;

            textBox3.Text = Total_Playlists.ToString();
            textBox3.BackColor = Color.Black;
            textBox3.ForeColor = Color.Orange;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.TextAlign = HorizontalAlignment.Center;
            textBox3.ReadOnly = true;
        }

        public void UpdateFavoriteTracks(int newValue, int newValue1, int newValue2)
        {
            Favorite_tracks = newValue;
            Total_tracks = newValue1;
            Total_Playlists = newValue2;
            Knopki();
        }

        private void PlayMusic(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Song) && outputDevice != null)
            {
                if (audioFile != null && audioFile.CurrentTime >= audioFile.TotalTime)
                {
                    audioFile.CurrentTime = TimeSpan.Zero;
                }

                outputDevice.Play();
                isPlaying = true;
                timer1.Start();
            }
        }

        private void StopMusic(object sender, EventArgs e)
        {
            if (outputDevice == null || string.IsNullOrEmpty(Song))
            {
                return;
            }

            if (isPlaying)
            {
                outputDevice.Stop();
                isPlaying = false;
                timer1.Stop();
                button2.Text = "▶";
            }
            else
            {
                if (audioFile != null && audioFile.CurrentTime >= audioFile.TotalTime)
                {
                    audioFile.CurrentTime = TimeSpan.Zero;
                }

                outputDevice.Play();
                isPlaying = true;
                timer1.Start();
                button2.Text = "■";
            }
            button2.BackColor = Color.Black;
            button2.ForeColor = Color.Gray;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            outputDevice?.Dispose();
            audioFile?.Dispose();
        }
    }
}