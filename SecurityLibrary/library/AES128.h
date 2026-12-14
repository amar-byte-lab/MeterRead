/****************************************************************************/
/*	File: AES128.h															*/
/*	Author:																	*/
/*	Created Date:															*/
/*	Last Modified:															*/
/*	Description: 															*/
/****************************************************************************/

#ifndef AES128_DEFINED
#define AES128_DEFINED

#define NO_OF_COLUMNS 4             // The number of columns comprising a State in AES. This is a constant in AES. Value=4
#define NO_OF_BITS 128	            // Calculate NO_OF_WORD and No of round from the enter no of bits (128,192 or 256) value.
#define NO_OF_WORD  (NO_OF_BITS/32) // The number of 32 bit words in the key.
#define NO_OF_ROUNF (NO_OF_WORD+ 6) // The number of rounds in AES Cipher. 10 is for 128 Encryption
typedef struct
{
    int nr;                     /*!<  number of rounds  */
    int *rk;               /*!<  AES round keys    */
    int *buf;           /*!<  unaligned data    */
}
mbedtls_aes_context;

void AES128_Encryption128(const unsigned char *AES_KEY,
						  unsigned char *plain_text,
				          unsigned char *cipher_text, 
						  unsigned char Channel_num);

void AES128_Cipher(unsigned char *plain_text,
	               unsigned char *cipher_text,
				   unsigned char Channel_num); 

void AES128_MixColumns(unsigned char Channel_num);
void AES128_ShiftRows(unsigned char Channel_num);
void AES128_SubBytes(unsigned char Channel_num);
void AES128_AddRoundKey( unsigned int round, unsigned char Channel_num);

void AES128_KeyExpansion(const unsigned char *AES_KEY, unsigned char Channel_num);

#endif
