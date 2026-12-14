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


