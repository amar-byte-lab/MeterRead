/****************************************************************************/
/*	File: Security.c														*/
/*	Author:																	*/
/*	Created Date:															*/
/*	Last Modified:															*/
/*	Description: 															*/
/****************************************************************************/

#include "securitylibrary.h"
#include "library/gcm.h"
#include "library/cipher.h"
#include "library/AES128.h"
#include "library/md5.h"
#include "library/sha1.h"

#include "SecurityUnwrap/aes.h"
#include "SecurityUnwrap/os.h"
#include "SecurityUnwrap/aes_wrap.h"
#include <string.h>

 /* Function: securityLibEncrypt
 * Description:
 *  encrypts the data for HLS Authentication and data transport secuirty
 * Arguments:
 *	encMethod    - The encryption method used, 2 for AES and 5 for GCM
 *  key          - The secret key
 *  keyLen		 - The key length in bytes
 *	plainText_p  - The plaintext
 *	ptLen        - The length of the plaintext (ciphertext length is the same)
 *	cipherText_p - The ciphertext
 *  initialisationVector - The initial vector
 *	ivLen	     - The length of the initial vector
 *	aad          - The additional authentication data (header)
 *	aadLen       - The length of the aad
 *	authTag      - The authentication tag
 * authTagLen   - Length of Auth Tag 8 / 12 bytes
 * Returns:
 *  unsigned char  - result 
 */
unsigned char aes_wrap_iv[ 8] =
{
 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6
};
/*****************************/
/******** SBOX Table *********/
/*****************************/
unsigned char sbox_table[256] =
{
    0x63, 0x7c, 0x77, 0x7b, 0xf2, 0x6b, 0x6f, 0xc5,
    0x30, 0x01, 0x67, 0x2b, 0xfe, 0xd7, 0xab, 0x76,
    0xca, 0x82, 0xc9, 0x7d, 0xfa, 0x59, 0x47, 0xf0,
    0xad, 0xd4, 0xa2, 0xaf, 0x9c, 0xa4, 0x72, 0xc0,
    0xb7, 0xfd, 0x93, 0x26, 0x36, 0x3f, 0xf7, 0xcc,
    0x34, 0xa5, 0xe5, 0xf1, 0x71, 0xd8, 0x31, 0x15,
    0x04, 0xc7, 0x23, 0xc3, 0x18, 0x96, 0x05, 0x9a,
    0x07, 0x12, 0x80, 0xe2, 0xeb, 0x27, 0xb2, 0x75,
    0x09, 0x83, 0x2c, 0x1a, 0x1b, 0x6e, 0x5a, 0xa0,
    0x52, 0x3b, 0xd6, 0xb3, 0x29, 0xe3, 0x2f, 0x84,
    0x53, 0xd1, 0x00, 0xed, 0x20, 0xfc, 0xb1, 0x5b,
    0x6a, 0xcb, 0xbe, 0x39, 0x4a, 0x4c, 0x58, 0xcf,
    0xd0, 0xef, 0xaa, 0xfb, 0x43, 0x4d, 0x33, 0x85,
    0x45, 0xf9, 0x02, 0x7f, 0x50, 0x3c, 0x9f, 0xa8,
    0x51, 0xa3, 0x40, 0x8f, 0x92, 0x9d, 0x38, 0xf5,
    0xbc, 0xb6, 0xda, 0x21, 0x10, 0xff, 0xf3, 0xd2,
    0xcd, 0x0c, 0x13, 0xec, 0x5f, 0x97, 0x44, 0x17,
    0xc4, 0xa7, 0x7e, 0x3d, 0x64, 0x5d, 0x19, 0x73,
    0x60, 0x81, 0x4f, 0xdc, 0x22, 0x2a, 0x90, 0x88,
    0x46, 0xee, 0xb8, 0x14, 0xde, 0x5e, 0x0b, 0xdb,
    0xe0, 0x32, 0x3a, 0x0a, 0x49, 0x06, 0x24, 0x5c,
    0xc2, 0xd3, 0xac, 0x62, 0x91, 0x95, 0xe4, 0x79,
    0xe7, 0xc8, 0x37, 0x6d, 0x8d, 0xd5, 0x4e, 0xa9,
    0x6c, 0x56, 0xf4, 0xea, 0x65, 0x7a, 0xae, 0x08,
    0xba, 0x78, 0x25, 0x2e, 0x1c, 0xa6, 0xb4, 0xc6,
    0xe8, 0xdd, 0x74, 0x1f, 0x4b, 0xbd, 0x8b, 0x8a,
    0x70, 0x3e, 0xb5, 0x66, 0x48, 0x03, 0xf6, 0x0e,
    0x61, 0x35, 0x57, 0xb9, 0x86, 0xc1, 0x1d, 0x9e,
    0xe1, 0xf8, 0x98, 0x11, 0x69, 0xd9, 0x8e, 0x94,
    0x9b, 0x1e, 0x87, 0xe9, 0xce, 0x55, 0x28, 0xdf,
    0x8c, 0xa1, 0x89, 0x0d, 0xbf, 0xe6, 0x42, 0x68,
    0x41, 0x99, 0x2d, 0x0f, 0xb0, 0x54, 0xbb, 0x16
};

void mbedtls_aes_init( mbedtls_aes_context *ctx )
{
    memset( ctx, 0, sizeof( mbedtls_aes_context ) );
}

 unsigned char securityLibEncrypt(unsigned char encMethod,
						         unsigned char *key,
						         unsigned short keyLen,
						         unsigned char *plainText_p,
                                 unsigned long  ptLen,
                                 unsigned char *cipherText_p,
						         unsigned char *initialisationVector,
						         unsigned short ivLen,
						         unsigned char *aad,
						         unsigned long aadLen,
						         unsigned char *authTag,
						         unsigned long authTagLen,
								 unsigned char Channel_num)


{
 switch(encMethod)
 {
			case(2):
				{
                 AES128_Encryption128(key,
						              plainText_p,
				                      cipherText_p, Channel_num);

					return 0; 
				break;
				}

			case(5):
				{
				/**
   				* \brief           GCM buffer encryption/decryption using a block cipher
				*
				* \note On encryption, the output buffer can be the same as the input buffer.
				*       On decryption, the output buffer cannot be the same as input buffer.
				*       If buffers overlap, the output buffer must trail at least 8 bytes
				*       behind the input buffer.
				*
			    * \param ctx       GCM context
				* \param mode      MBEDTLS_GCM_ENCRYPT or MBEDTLS_GCM_DECRYPT
				* \param length    length of the input data
				* \param iv        initialization vector
				* \param iv_len    length of IV
				* \param add       additional data
				* \param add_len   length of additional data
				* \param input     buffer holding the input data
				* \param output    buffer for holding the output data
				* \param tag_len   length of the tag to generate
				* \param tag       buffer for holding the tag
				*
				* \return         0 if successful
                */
                /*******gcm context initialization*******/
                mbedtls_gcm_context ctx;
                mbedtls_gcm_init(&ctx );
	            mbedtls_gcm_setkey(&ctx, MBEDTLS_CIPHER_ID_AES, key, 128 , Channel_num);//key in bits

                if((mbedtls_gcm_crypt_and_tag( &ctx,
					                          1,
											  ptLen,
											  initialisationVector,
											  ivLen,
											  aad,
											  aadLen,
											  plainText_p,
											  cipherText_p,
											  authTagLen,
                                              authTag,
											  Channel_num))!=0)
                  return 1; 
				break;
				}
 }
 return 0;
}


/*
 * Function: securityLibDecrypt
 * Description:
 *  decrypts the data for HLS Authentication and data transport secuirty
 * Arguments:
 *	encMethod    - The encryption method used, 2 for AES and 5 for GCM
 *  key          - The secret key
 *  keyLen		 - The key length in bytes
 *	plainText_p  - The plaintext
 *	ptLen        - The length of the plaintext (ciphertext length is the same)
 *	cipherText_p - The ciphertext
 *  initialisationVector - The initial vector
 *	ivLen	     - The length of the initial vector
 *	aad          - The additional authentication data (header)
 *	aadLen       - The length of the aad
 *	authTag      - The authentication tag
 * authTagLen   - Length of Auth Tag 8 / 12 bytes
 * Returns:
 *  unsigned char  - result 
 */
 unsigned char securityLibDecrypt(unsigned char encMethod,
						         unsigned char *key,
						         unsigned short keyLen,
						         unsigned char *plainText_p,
                                 unsigned long  ptLen,
                                 unsigned char *cipherText_p,
						         unsigned char *initialisationVector,
						         unsigned short ivLen,
						         unsigned char *aad,
						         unsigned long aadLen,
						         unsigned char *authTag,
						         unsigned long authTagLen,
								 unsigned char Channel_num)


{
 int ret=0;
 switch(encMethod)
 {
			case(2):
				{
                /*mbedtls_aes_context crt;
                mbedtls_aes_init(&crt);
                mbedtls_aes_setkey_dec(&crt,key,128);
				if((ret=mbedtls_aes_crypt_ecb(&crt,
                                           0,
                                           plainText_p,
                                           cipherText_p))!=0)
					return 1;*/
				break;
				}

			case(5):
				{
				/**
				 * \brief           GCM buffer authenticated decryption using a block cipher
				 *
				 * \note On decryption, the output buffer cannot be the same as input buffer.
				 *       If buffers overlap, the output buffer must trail at least 8 bytes
				 *       behind the input buffer.
                 *
				 * \param ctx              GCM context
                 * \param ptLen            length of the input data
                 * \param initialisationVector        initialization vector
                 * \param ivLen            length of IV
                 * \param aad              additional data
                 * \param aadLen           length of additional data
                 * \param authTag          buffer holding the tag
                 * \param authTagLen       length of the tag
                 * \param cipherText_p     cipher text to be decrypted
                 * \param plainText_p      output buffer for "Plain text" to be obtained after decryption
                 *
                 * \return         0 if successful and authenticated,
                 *                 MBEDTLS_ERR_GCM_AUTH_FAILED if tag does not match
                 */
				mbedtls_gcm_context ctx;
                mbedtls_gcm_init(&ctx );
	            mbedtls_gcm_setkey(&ctx, MBEDTLS_CIPHER_ID_AES, key, 128, Channel_num );//key in bits
                if((mbedtls_gcm_auth_decrypt( &ctx,
											  ptLen,
											  initialisationVector,
											  ivLen,
											  aad,
											  aadLen,
											  authTag,
											  authTagLen,
											  cipherText_p,
											  plainText_p, 
											  Channel_num))!=0)
					return 1;
				 break;
				}
 }
  return ret;
}


    /************This handles each blocks of plaintext separately for AES_GCM Encryption/Decryption***********/

 /* Function: securityStepwiseEncDec
 * Description:This handles each blocks of plaintext separately for AES_GCM encryption/Decryption!
 *  encrypts/decrypts the data for HLS Authentication and data transport secuirty
 * Arguments:
 *  ctx          - GCM context srtucture
 *  step         - 1->Set the key and initialse (mbedtls_gcm_starts)
                   2->Process the data and it has to be a multiple of 16 (mbedtls_gcm_update)
				   3->Get the authentication tag after all the plain text has been processed(mbedtls_gcm_finish)
 *  mode         - 1->Encryption
                 - 0->Decryption
 *  key          - The secret key
 *  keyLen		 - The key length in bytes
 *	ptLen        - The length of the plaintext (ciphertext length is the same)
 *  initialisationVector - The initialilazation vector(IV)
 *	ivLen	     - The length of the initialilazation vector
 *	aad          - The additional authentication data (header)
 *	aadLen       - The length of the aad
 *  input        - Buffer holding the input data(Encryption(plaintext)/
 *                                               Decryption(ciphertext))
 *  output       - Buffer holding the output data(Encryption(ciphertext)/)
		                                          Decryption(plaintext))
 *	authTag      - The authentication tag	
 *  authTagLen   - Length of Auth Tag 8 / 12 bytes
 *  flag         - (flag == 2) To control aditional authentication data 
 *  Returns:     - 0 if successful or MBEDTLS_ERR_GCM_BAD_INPUT
 * unsigned char - result 
 */

 unsigned char securityStepwiseEncDec( mbedtls_gcm_context *ctx,
	                          unsigned char step,
							  unsigned char mode,
							  unsigned char *key,
							  unsigned short keyLen,
                              unsigned long ptLen,
                              unsigned char *initialisationVector,
                              unsigned short ivLen,
                              unsigned char *aad,
                              unsigned long aadLen,
                              unsigned char *input,
                              unsigned char *output,
                              unsigned long authTagLen,
                              unsigned char *authTag , 
							  unsigned char Channel_num,
							  unsigned char flag)
{  
 unsigned char ret=0;
 switch(step)
 { 
   
   case(1):
	 { 

	   /**
		* \brief                             Generic GCM stream start function
		* \param ctx                         GCM context
		* \param mode                        MBEDTLS_GCM_ENCRYPT or MBEDTLS_GCM_DECRYPT
		* \param initialisationVector        initialization vector
		* \param ivLen					     length of IV
		* \param add					     additional data (or NULL if length is 0)
		* \param aadLen				     	 length of additional data
		*  flag                              (flag == 2) To control aditional authentication data 
		* \return							 0 if successful or MBEDTLS_ERR_GCM_BAD_INPUT
		*/
     
      /*******General initialization*******/
	if(flag !=2)
		{
        mbedtls_gcm_init(ctx );
	    mbedtls_gcm_setkey(ctx, MBEDTLS_CIPHER_ID_AES, key, 128 , Channel_num);//key in bits
	    }
     if( ( ret = mbedtls_gcm_starts(ctx,mode, initialisationVector, ivLen, aad, aadLen,Channel_num,flag ) ) != 0 )
        return( ret );

      return( 0 );
	}

   case(2):
     {
		/**
		* \brief           Generic GCM update function. Encrypts/decrypts using the
		*                  given GCM context. Expects input to be a multiple of 16
		*                  bytes! Only the last call before mbedtls_gcm_finish() can be less
		*                  than 16 bytes!
		* \note            On decryption, the output buffer cannot be the same as input buffer.
		*                  If buffers overlap, the output buffer must trail at least 8 bytes
		*                  behind the input buffer.
		* \param ctx             GCM context
		* \param ptLen           length of the input data
		* \param input     buffer holding the input data
		* \param output    buffer for holding the output data
		* \return                0 if successful or MBEDTLS_ERR_GCM_BAD_INPUT
		*/

      if( ( ret = mbedtls_gcm_update(ctx, ptLen, input, output,Channel_num) ) != 0 )
        return( ret );

      return( 0 );
	}

  case(3):
	 {
        /**
        * \brief           Generic GCM finalisation function. Wraps up the GCM stream
		*                  and generates the tag. The tag can have a maximum length of
		*                  16 bytes.
		* \param ctx           GCM context
		* \param authTag       buffer for holding the tag (may be NULL if tag_len is 0)
		* \param authTagLen    length of the tag to generate
		* \return              0 if successful or MBEDTLS_ERR_GCM_BAD_INPUT
		*/

     if( ( ret = mbedtls_gcm_finish(ctx, authTag, authTagLen,Channel_num) ) != 0 )
        return( ret );

       return 0;
	 }
 }
 return 0;
}

/*
 * Function: securityLibHash
 * Description:
 *  decrypts the data for HLS Authentication and data transport secuirty
 * Arguments:
 *	hashMethod   - Hashing algorithm used, 3 for MD5 and 4 for SHA1
 *	plainText_p  - The plaintext
 *	ptLen        - The length of the plaintext (ciphertext length is the same)
 *	cipherText_p - The ciphertext
 * Returns:
 *  unsigned char  - result
 */
 unsigned char securityLibHash(unsigned char hashMethod,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p)
{
	switch(hashMethod)
	{
		case(3):
		{
			unsigned char tmp[16];
			hash_state md;
			md5_init(&md);
            md5_process(&md, (unsigned char *)plainText_p, (unsigned long)ptLen);
            md5_done(&md, tmp);
			memcpy(cipherText_p,tmp,16);
			cipherText_p[16]= '\0';
			break;
		}
		case(4):
		{
			unsigned char tmp[20];
			hash_state md;
            sha1_init(&md);
		    sha1_process(&md,(unsigned char *)plainText_p, (unsigned long)ptLen);
		    sha1_done(&md, tmp);
			memcpy(cipherText_p,tmp,20);
			cipherText_p[20]= '\0';
			break;
		}
	}

	return 0;
}

  void xor_128(unsigned char *a, unsigned char *b, unsigned char *out)
{
    int i;
    for (i=0;i<16; i++)
    {
        out[i] = a[i] ^ b[i];
    }
}

void xor_32(unsigned char *a, unsigned char *b, unsigned char *out)
{
    int i;
    for (i=0;i<4; i++)
    {
        out[i] = a[i] ^ b[i];
    }
}
unsigned char swbox(unsigned char a)
{
     	
    return sbox_table[(int)a];
}

void next_key(unsigned char *key, int round)
{
    unsigned char rcon;
    unsigned char sbox_key[4];
    unsigned char rcon_table[12] =
    {
        0x01, 0x02, 0x04, 0x08, 0x10, 0x20, 0x40, 0x80,
        0x1b, 0x36, 0x36, 0x36
    };

    sbox_key[0] = swbox(key[13]);
    sbox_key[1] = swbox(key[14]);
    sbox_key[2] = swbox(key[15]);
    sbox_key[3] = swbox(key[12]);

    rcon = rcon_table[round];

    xor_32(&key[0], sbox_key, &key[0]);
    key[0] = key[0] ^ rcon;

    xor_32(&key[4], &key[0], &key[4]);
    xor_32(&key[8], &key[4], &key[8]);
    xor_32(&key[12], &key[8], &key[12]);
}

void byte_sub(unsigned char *in, unsigned char *out)
{
    int i;
    for (i=0; i< 16; i++)
    {
        out[i] = swbox(in[i]);
    }
}

void shift_row(unsigned char *in, unsigned char *out)
{
    out[0] =  in[0];
    out[1] =  in[5];
    out[2] =  in[10];
    out[3] =  in[15];
    out[4] =  in[4];
    out[5] =  in[9];
    out[6] =  in[14];
    out[7] =  in[3];
    out[8] =  in[8];
    out[9] =  in[13];
    out[10] = in[2];
    out[11] = in[7];
    out[12] = in[12];
    out[13] = in[1];
    out[14] = in[6];
    out[15] = in[11];
}

void mix_column(unsigned char *in, unsigned char *out)
{
    int i;
    unsigned char add1b[4];
    unsigned char add1bf7[4];
    unsigned char rotl[4];
    unsigned char swap_halfs[4];
    unsigned char andf7[4];
    unsigned char rotr[4];
    unsigned char temp[4];
    unsigned char tempb[4];

    for (i=0 ; i<4; i++)
    {
        if ((in[i] & 0x80)== 0x80)
            add1b[i] = 0x1b;
        else
            add1b[i] = 0x00;
    }

    swap_halfs[0] = in[2];    /* Swap halfs */
    swap_halfs[1] = in[3];
    swap_halfs[2] = in[0];
    swap_halfs[3] = in[1];

    rotl[0] = in[3];        /* Rotate left 8 bits */
    rotl[1] = in[0];
    rotl[2] = in[1];
    rotl[3] = in[2];

    andf7[0] = in[0] & 0x7f;
    andf7[1] = in[1] & 0x7f;
    andf7[2] = in[2] & 0x7f;
    andf7[3] = in[3] & 0x7f;

    for (i = 3; i>0; i--)    /* logical shift left 1 bit */
    {
        andf7[i] = andf7[i] << 1;
        if ((andf7[i-1] & 0x80) == 0x80)
        {
            andf7[i] = (andf7[i] | 0x01);
        }
    }
    andf7[0] = andf7[0] << 1;
    andf7[0] = andf7[0] & 0xfe;

    xor_32(add1b, andf7, add1bf7);

    xor_32(in, add1bf7, rotr);

    temp[0] = rotr[0];         /* Rotate right 8 bits */
    rotr[0] = rotr[1];
    rotr[1] = rotr[2];
    rotr[2] = rotr[3];
    rotr[3] = temp[0];

    xor_32(add1bf7, rotr, temp);
    xor_32(swap_halfs, rotl,tempb);
    xor_32(temp, tempb, out);
}


/*************************************************************/
/* aes128k128d()                                             */
/* Performs a 128 bit AES encrypt with                       */
/* 128 bit data.                                             */
/*************************************************************/
void aes128k128d(unsigned char *key, unsigned char *data, unsigned char *ciphertext)
{
    int round;
    int i;
    unsigned char intermediatea[16];
    unsigned char intermediateb[16];
    unsigned char round_key[16];

    for(i=0; i<16; i++) round_key[i] = key[i];

    for (round = 0; round < 11; round++)
    {
        if (round == 0)
        {
            xor_128(round_key, data, ciphertext);
            next_key(round_key, round);         
        }
        else if (round == 10)
        {
            byte_sub(ciphertext, intermediatea);
            shift_row(intermediatea, intermediateb);
            xor_128(intermediateb, round_key, ciphertext);          
        }
        else    /* 1 - 9 */
        {
            byte_sub(ciphertext, intermediatea);
            shift_row(intermediatea, intermediateb);
            mix_column(&intermediateb[0], &intermediatea[0]);
            mix_column(&intermediateb[4], &intermediatea[4]);
            mix_column(&intermediateb[8], &intermediatea[8]);
            mix_column(&intermediateb[12], &intermediatea[12]);
            xor_128(intermediatea, round_key, ciphertext);
            next_key(round_key, round);
        }
    }

}

/**
 * securityAESUnwrap - Unwrap key with AES Key Wrap Algorithm (128-bit KEK) (RFC3394)
 * @kek: Key encryption key (KEK)
 * @n: Length of the plaintext key in 64-bit units; e.g., 2 = 128-bit = 16
 * bytes
 * @cipher: Wrapped key to be unwrapped, (n + 1) * 64 bits
 * @plain: Plaintext key, n * 64 bits
 * Returns: 0 on success, -1 on failure (e.g., integrity verification failed)
 */
 int securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain)
{
        u8 a[8], *r, b[16];
        int i, j;
        u32 ctx[44];

        /* 1) Initialize variables. */
        os_memcpy(a, cipher, 8);
        r = plain;
        os_memcpy(r, cipher + 8, 8 * n);

		aes_decrypt_init(ctx, kek, 16);
        if (ctx == NULL)
                return -1;

        /* 2) Compute intermediate values.
         * For j = 5 to 0
         *     For i = n to 1
         *         B = AES-1(K, (A ^ t) | R[i]) where t = n*j+i
         *         A = MSB(64, B)
         *         R[i] = LSB(64, B)
         */
        for (j = 5; j >= 0; j--) {
                r = plain + (n - 1) * 8;
                for (i = n; i >= 1; i--) {
                        os_memcpy(b, a, 8);
                        b[7] ^= n * j + i;

                        os_memcpy(b + 8, r, 8);
                        aes_decrypt(ctx, b, b);
                        os_memcpy(a, b, 8);
                        os_memcpy(r, b + 8, 8);
                        r -= 8;
                }
        }

        /* 3) Output results.
         *
         * These are already in @plain due to the location of temporary
         * variables. Just verify that the IV matches with the expected value.
         */
        for (i = 0; i < 8; i++) {
                if (a[i] != 0xa6)
                        return -1;
        }

        return 0;
}

  int securityAESWrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher)
{
    int i;
    int j;
    int k;
    unsigned char *tek;
    unsigned char *iv;

    unsigned char aes_input[16];
    unsigned char aes_output[16];

    unsigned char a_r[24];
    unsigned char *a;
    unsigned char *r1;
    unsigned char *r2;
    unsigned char t;

    a = cipher;	  /* a is the 64 lower bits of a_r  */
    r1 = cipher+8;   /* r1 is the middle 64 bits of a_r */
    r2 = cipher+16;  /* r2 is the upper 64 bits of a_r   */
    tek = plain;
	iv  = aes_wrap_iv ; 
	
	/* Transfer tek and IV into the input vector */
	for (i=0;i<8;i++)
	{
		r1[i]=tek[i];
		r2[i]=tek[i+8];
		a[i]=iv[i];
	}

	t = 0x01;
	for (k=0; k<6; k++)
	{
		for (j=0;j<8;j++)
		{
			aes_input[j]=a[j];
			aes_input[j+8]=r1[j];
		}
		aes128k128d(kek, aes_input, aes_output);
		for(i=0;i<8;i++)
		{
			r1[i] = aes_output[i+8];
			a[i] = aes_output[i];
		}
		a[7] = a[7]^t;
		t++;
		for (j=0;j<8;j++)
		{
			aes_input[j]=a[j];
			aes_input[j+8]=r2[j];
		}
		aes128k128d(kek, aes_input, aes_output);
		for(i=0;i<8;i++)
		{
			a[i] = aes_output[i];
			r2[i] = aes_output[i+8];
		}
		a[7] = a[7]^t;
		t++;
	}
    return 0;
}


