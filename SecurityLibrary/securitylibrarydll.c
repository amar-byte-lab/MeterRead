/****************************************************************************/
/*                               DISCLAIMER:                                */
/*                      This file contains sample code.                     */
/*     Such sample code described herein is provided on an "as is"          */
/*    basis, without warranty of any kind, not even implied warranties of   */
/*  non-infringement, merchantability or fitness  for a particular purpose, */
/*                 to the fullest extent permitted by law.                  */
/*                                                                          */
/*                 THIS CODE IS NOT RECOMMENDED FOR USE IN                  */
/*                   PRODUCTION SYSTEMS OR PRODUCTION USE.                  */
/*                                                                          */
/*   Kalkitech does not warrant, guarantee or make any representations      */
/* regarding the use, results of use, accuracy, timeliness or completeness  */
/* of any data or information relating to the sample code. Kalkitech        */
/* disclaims all warranties, express or implied, and in particular,         */
/* disclaims all warranties of merchantability, fitness for a particular    */
/* purpose, and warranties related to the code, or any service or software  */
/*                             related thereto.                             */
/*                                                                          */
/*  Kalkitech shall not be liable for any direct, indirect or consequential */
/*  damages or costs of any type arising out of any action taken by you or  */
/*   others related to the sample code. Such sample code provided herein is */
/*      for illustrative purposes only, has not passed through Kalkitech    */
/*   standard testing and validation and is not intended for any production */
/*  use. Such sample code is not subject to Kalkitech agreements related to */
/*                 Sales, Technical Support, or Licensing.                  */
/****************************************************************************/

#include "securitylibrarydll.h"

SECURITYLIBRARY_API unsigned char WINAPIV dll_securityLibEncrypt(unsigned char encMethod,
						  unsigned char *key,
						  unsigned short keyLen,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p,
						  unsigned char *initialisationVector,
						  unsigned short ivLen,
						  unsigned char *aad,
						  unsigned short aadLen,
						  unsigned char *authTag,
						  unsigned long authTagLen,
						  unsigned char channelNo)
{
	return securityLibEncrypt(encMethod, key, keyLen, plainText_p, ptLen, cipherText_p, initialisationVector, ivLen, aad, aadLen, authTag, authTagLen, channelNo);
}

SECURITYLIBRARY_API unsigned char WINAPIV dll_securityLibDecrypt(unsigned char encMethod,
						  unsigned char *key,
						  unsigned short keyLen,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p,
						  unsigned char *initialisationVector,
						  unsigned short ivLen,
						  unsigned char *aad,
						  unsigned short aadLen,
						  unsigned char *authTag,
						  unsigned long authTagLen,
						  unsigned char channelNo)
{
	return securityLibDecrypt(encMethod, key, keyLen, plainText_p, ptLen, cipherText_p, initialisationVector, ivLen, aad, aadLen, authTag, authTagLen, channelNo);
}

SECURITYLIBRARY_API unsigned char WINAPIV dll_stepwiseEncDec( mbedtls_gcm_context *ctx,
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
                              unsigned char *authTag,
							  unsigned char channelNo,
							  unsigned char flag)
{
	return securityStepwiseEncDec(ctx, step, mode, key, keyLen,
										ptLen, initialisationVector, ivLen,
										aad, aadLen, input, output,
										authTagLen, authTag, channelNo, flag);
}

SECURITYLIBRARY_API unsigned char WINAPIV dll_securityLibHash(unsigned char hashMethod,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p)
{
	return securityLibHash(hashMethod, plainText_p, ptLen, cipherText_p);
}

SECURITYLIBRARY_API int WINAPIV dll_securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain)
{
	return securityAESUnwrap(kek, n, cipher, plain);
}
SECURITYLIBRARY_API int WINAPIV dll_securityAESwrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher)
{
	return securityAESWrap(kek, plain, cipher );
}