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

#include <windows.h>

#include "securitylibrary.h"

/* The following ifdef block is the standard way of creating macros which make exporting */
/* from a DLL simpler. All files within this DLL are compiled with the SECURITYLIBRARY_EXPORTS */
/* symbol defined on the command line. this symbol should not be defined on any project */
/* that uses this DLL. This way any other project whose source files include this file see */
/* SECURITYLIBRARY_API functions as being imported from a DLL, whereas this DLL sees symbols */
/* defined with this macro as being exported. */

#ifdef SECURITYLIBRARY_EXPORTS
#define SECURITYLIBRARY_API __declspec(dllexport)
#else
#define SECURITYLIBRARY_API __declspec(dllimport)
#endif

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
						  unsigned char channelNo);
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
						  unsigned char channelNo);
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
							  unsigned char flag);

SECURITYLIBRARY_API unsigned char WINAPIV dll_securityLibHash(unsigned char hashMethod,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p);

SECURITYLIBRARY_API int WINAPIV dll_securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain);
SECURITYLIBRARY_API int WINAPIV dll_securityAESwrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher);