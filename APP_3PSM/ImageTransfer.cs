using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Utilities;
using ApplicationInterface;

namespace APP_3Phase
{
    public class imagedata
    {
        public string img_identifier;
        public UInt32 img_size;
    }


    public class ImageTransfer
    {

        // 0.1.10.0.10.FF

        public LayerInterface objl1 = new LayerInterface();

        public delegate void UpdateMainMsgHandler(object sender, UpdateEventArgs e);
       
      

        public enum IMAGE_TRANSFER_STATUS
        {
            IMGAE_TRANSFER_NOT_INITIATED = 0,
            IMAGE_TRANSFER_INITIATED,
            IMAGE_VERIFICATION_INITIATED,
            IMAGE_VERIFICATION_SUCCESSFULLY,
            IMAGE_VERIFICATION_FAILED,
            IMAGE_ACTIVICATION_INITIATED,
            IMAGE_ACTIVICATION_SUCCESSFULLY,
            IMAGE_ACTIVICATION_FAILED,
        }

        public static byte class_id = 0x12;
        public static byte[] logical_name = new byte[] { 0x00, 0x01, 0x10, 0x00, 0x10, 0xFF };
        public UInt32 image_block_size;
        public string img_transfer_block_status;
        public UInt32 img_first_not_transfered_block_number;
        public bool img_trabsfer_enabled;
        public ushort img_transfer_status;
        public UInt32 img_to_activate_info;
        //public List<Constant.img_to_activate_info_element> listarr_img_activate_info = new List<Constant.img_to_activate_info_element>();

        // attribute IDs
        public static byte id_logical_name = 0x01;
        public static byte id_image_block_size = 0x02;
        public static byte id_img_transfer_block_status = 0x03;
        public static byte id_img_first_not_transfered_block_number = 0x04;
        public static byte id_img_trabsfer_enabled = 0x05;
        public static byte id_img_transfer_status = 0x06;
        public uint uintmycrc;

        public void getImageBlocksize(byte[] recvbuffer)
        {
            UInt16 myval1 = (UInt16)(0x100 * recvbuffer[0x13] + recvbuffer[0x14]);
            UInt16 myval2 = (UInt16)(0x100 * recvbuffer[0x15] + recvbuffer[0x16]);
            //image_block_size = (UInt32)(0x10000 * myval1 + myval2);
            image_block_size = 120;
          
        }

       public bool getImageBlocjsize()
       {
           //if(!objl1.ReadByteFromMeterUserQuery(class_id, logical_name, id_image_block_size)) return false;
           //getImageBlocksize(GlobalObjects.objSerialComm.ReceiveBuffer);
            return true; ;
       }

        public bool image_transfer_initiate(imagedata data)
        {
             
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            byte[] imgidentifier = encoding.GetBytes(data.img_identifier);
            byte[] bytesize = BitConverter.GetBytes(data.img_size);
            Array.Reverse(bytesize);
            return false;
            
            
        }

        public bool image_block_transfer(UInt32 blocknumber, string imgdata, byte lastblockstatus, bool methodblock)
        {
            
            UInt16 imagesize = (UInt16)imgdata.Length;
            byte[] byteArray = BitConverter.GetBytes(imagesize);
            Array.Reverse(byteArray);
            byte[] byteBlockno = BitConverter.GetBytes(blocknumber);
            Array.Reverse(byteBlockno);
            if (blocknumber == 1)
                uintmycrc = 0xffffffff;
           
            mycrc objcrc = new mycrc();
            uintmycrc = objcrc.ComputeChecksum(byteArray, uintmycrc);

            return false;// (objl1.ImageBlockToMeter(mymethod_id, byteArray, byteBlockno, imgdata, lastblockstatus, methodblock));
          
        }

        public uint crc32(byte []barr, uint crc)
        {

            return (~crc);
        }

    }
}
