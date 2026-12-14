/****************************************************************************/
/*	File: Security.h															*/
/*	Author:																	*/
/*	Created Date:															*/
/*	Last Modified:															*/
/*	Description: 															*/
/****************************************************************************/
#ifndef SECURITYECDSA_H
#define SECURITYECDSA_H

#include "library/cipher.h"
#include "library/gcm.h"
#include "library/config.h"
#include "SecurityUnwrap/aes.h"
#define NUM_OF_DLMS_CHANNELS_SUPPORT_SECUIRTY 2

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
/*******************************************************/
/**** Function Prototypes - AES key wrap algorithm*****/
/******************************************************/

void bitwise_xor(unsigned char *ina, unsigned char *inb, unsigned char *out);
void get_test_case(      int test_case,
                    unsigned char *tek,
			unsigned char *kek,
			unsigned char *iv);

void xor_128(unsigned char *a, unsigned char *b, unsigned char *out);
void xor_32(unsigned char *a, unsigned char *b, unsigned char *out);
unsigned char swbox(unsigned char a);
void next_key(unsigned char *key, int round);
void byte_sub(unsigned char *in, unsigned char *out);
void shift_row(unsigned char *in, unsigned char *out);
void mix_column(unsigned char *in, unsigned char *out);
void add_round_key( unsigned char *shiftrow_in,
                    unsigned char *mcol_in,
                    unsigned char *block_in,
                    int round,
                    unsigned char *out);
void aes128k128d(unsigned char *key, unsigned char *data, unsigned char *ciphertext);
int aes_wrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher);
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
								 unsigned char Channel_num);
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
								 unsigned char Channel_num);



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
							  unsigned char flag);
	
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
                          unsigned char *cipherText_p);

/**
 * securityAESUnwrap - Unwrap key with AES Key Wrap Algorithm (128-bit KEK) (RFC3394)
 * @kek: Key encryption key (KEK)
 * @n: Length of the plaintext key in 64-bit units; e.g., 2 = 128-bit = 16
 * bytes
 * @cipher: Wrapped key to be unwrapped, (n + 1) * 64 bits
 * @plain: Plaintext key, n * 64 bits
 * Returns: 0 on success, -1 on failure (e.g., integrity verification failed)
 */
int securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain);

#endif /* SecurityECDSA */