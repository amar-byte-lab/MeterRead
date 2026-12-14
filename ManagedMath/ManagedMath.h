// ManagedMath.h

#pragma once
#include "stdafx.h"
extern "C"
{
	#include "securitylibrarydll.h"
}
using namespace System;

namespace ManagedMath {

	public ref class Class1
	{
		// TODO: Add your methods for this class here.

	private:

		unsigned char m_securityLibEncrypt(unsigned char encMethod,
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


		unsigned char m_securityLibDecrypt(unsigned char encMethod,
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




		unsigned char m_securityStepwiseEncDec( mbedtls_gcm_context *ctx,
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



		unsigned char m_securityLibHash(unsigned char hashMethod,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p);



		 int m_securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain);
         int m_securityAESWrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher);

		public:
		
		
		
		unsigned char p_securityLibEncrypt(unsigned char encMethod,
							    array<byte>^  key,
						         unsigned short keyLen,
						         array<byte>^  plainText_p,
                                 unsigned long  ptLen,
                                 array<byte>^%  cipherText_p,
						         array<byte>^  initialisationVector,
						         unsigned short ivLen,
						         array<byte>^  aad,
						         unsigned long aadLen,
						         array<byte>^%  authTag,
						         unsigned long authTagLen,
								 unsigned char Channel_num);

		unsigned char p_securityLibDecrypt(unsigned char encMethod,
						          array<byte>^ key,
						         unsigned short keyLen,
						         array<byte>^% plainText_p,
                                 unsigned long  ptLen,
                                 array<byte>^ cipherText_p,
						         array<byte>^ initialisationVector,
						         unsigned short ivLen,
						         array<byte>^ aad,
						         unsigned long aadLen,
						         array<byte>^% authTag,
						         unsigned long authTagLen,
								 unsigned char Channel_num);




		unsigned char p_securityStepwiseEncDec( mbedtls_gcm_context *ctx,
	                          unsigned char step,
							  unsigned char mode,
							  String ^ key,
							  unsigned short keyLen,
                              unsigned long ptLen,
                              String ^ initialisationVector,
                              unsigned short ivLen,
                              String ^ aad,
                              unsigned long aadLen,
                              String ^ input,
                              String ^ output,
                              unsigned long authTagLen,
                              String ^ authTag ,
							  unsigned char Channel_num,
							  unsigned char flag);



		unsigned char p_securityLibHash(unsigned char hashMethod,
						  String ^ plainText_p,
                          unsigned short  ptLen,
                           String ^ cipherText_p);



		 int p_securityAESUnwrap( String ^ kek, int n, String ^ cipher,  String ^ plain);
	     int p_securityAESWrap( array<byte>^ kek, array<byte>^ plain,  array<byte>^% cipher);

	};
}
