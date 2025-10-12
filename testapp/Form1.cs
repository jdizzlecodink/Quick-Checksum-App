using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace testapp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        /*
         * **********************************************************************************
         * 
         * this is a simple checksum app developed by:
         * 
         * Justin McClanahan
         * Clay Bussell
         * 
         * **********************************************************************************
         * 
         * it uses simple controls and libraries to read a file and determine an hash output.
         * 
         * it is not meant for intensive use and should not be used in any professional 
         * or personal settings.
         * 
         * **********************************************************************************
         */




        //here we handle the event where the user clicks the button to browse files
        private void BTNopenfiles_Click(object sender, EventArgs e)
        {
            using(OpenFileDialog ofd = new OpenFileDialog())  //using a windows library
            {
                ofd.Title = "Select File";
                ofd.Filter = "All FIles (*.*)|*.*"; //set the open files dialog defaults

                if(ofd.ShowDialog() == DialogResult.OK)
                {
                    TXTfilepath.Text = ofd.FileName; //here we set the file name + filepath, so we know where to look
                    TXTchecksum.Text = "";  //clear the output box
                }
            }
        }


        //here we handle the event where the user clicks the calculate checksum button
        private void BTNcalculatehash_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(TXTfilepath.Text)) //if the file path is empty
            {
                MessageBox.Show("Please select a file before calculating hash.", "No file selected.", MessageBoxButtons.OK, MessageBoxIcon.Warning); //show error
                return;
            }

            if(!File.Exists(TXTfilepath.Text)) //if the file does not exist
            {
                MessageBox.Show("Selected file does not exist.", "file not found", MessageBoxButtons.OK, MessageBoxIcon.Error); //show error
                return;
            }

            try // try to do the following
            {
                Cursor = Cursors.WaitCursor; //make the cursor do a jig
                string hash = CalculateFileChecksum(TXTfilepath.Text, CBXhashtype.SelectedItem.ToString()); //calculate the checksum 
                TXTchecksum.Text = hash; //display the checksum value to the output box
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Error calculating checksum: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); //if there are any errors, show here
            }
            finally
            {
                Cursor = Cursors.Default; // if it takes too long, just make the cursor stop spinning
            }
        }


        //here we determine what algo to use and use a library to compute the hash
        private string CalculateFileChecksum(string filePath, string hashType)
        {
            using(var stream = File.OpenRead(filePath)) //using a filestram we open and read the file
            {

                HashAlgorithm algorithm = null; //initialize the HashAlgorithm object

                switch(hashType)
                {
                    case "MD5":
                        algorithm = MD5.Create();  //using a switch statement we determine the hash algo
                        break;

                    case "SHA1":
                        algorithm = SHA1.Create();
                        break;

                    case "SHA256":
                        algorithm = SHA256.Create();
                        break;

                    default:
                        algorithm = SHA256.Create(); //set the default to SHA256
                        break;


                }


                using (algorithm) //using  the selected algorithm
                {
                    byte[] hashBytes = algorithm.ComputeHash(stream); //we compute the hash from the filestream we are reading
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant(); //we return the hash in readable form
                }
            }
        }


        //here we handle the event where the user wants to copy the hash
        private void BTNcopyhash_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(TXTchecksum.Text)) //make sure the output box is not empty
            {
                Clipboard.SetText(TXTchecksum.Text); //copy it to the clipboard
                MessageBox.Show("The checksum has been copied to your clipboard.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); // show the user it has been copied
            }
        }


        //show a message when the app loads
        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("This Windows Form application was developed by: \n Justin McClanahan \n Clay Bussel (Ben)", "App Developed by", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
