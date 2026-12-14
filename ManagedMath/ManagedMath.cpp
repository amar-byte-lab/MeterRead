// This is the main DLL file.

#pragma once
#include "stdafx.h"
#include "ManagedMath.h"
using namespace System::Runtime::InteropServices;



unsigned char  ManagedMath::Class1::m_securityLibEncrypt(unsigned char encMethod,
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

	return dll_securityLibEncrypt(encMethod, key, keyLen, plainText_p, ptLen, cipherText_p, initialisationVector, ivLen, aad, aadLen, authTag, authTagLen, Channel_num);
}


		unsigned char  ManagedMath::Class1::m_securityLibDecrypt(unsigned char encMethod,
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
			return dll_securityLibDecrypt(encMethod, key, keyLen, plainText_p, ptLen, cipherText_p, initialisationVector, ivLen, aad, aadLen, authTag, authTagLen, Channel_num);
		}

		 unsigned char  ManagedMath::Class1::m_securityStepwiseEncDec( mbedtls_gcm_context *ctx,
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
			 return dll_stepwiseEncDec(ctx, step, mode, key, keyLen,
										ptLen, initialisationVector, ivLen,
										aad, aadLen, input, output,
										authTagLen, authTag, Channel_num, flag);
		 }



		unsigned char  ManagedMath::Class1::m_securityLibHash(unsigned char hashMethod,
						  unsigned char *plainText_p,
                          unsigned short  ptLen,
                          unsigned char *cipherText_p)
		{
			return dll_securityLibHash(hashMethod, plainText_p, ptLen, cipherText_p);
		}



		int  ManagedMath::Class1::m_securityAESUnwrap(const u8 *kek, int n, const u8 *cipher, u8 *plain)
		{
			return dll_securityAESUnwrap(kek, n, cipher, plain);
		}
        int  ManagedMath::Class1::m_securityAESWrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher)
		{
			return  dll_securityAESwrap(kek, plain, cipher);
		}

		unsigned char ManagedMath::Class1::p_securityLibEncrypt(unsigned char encMethod,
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
								 unsigned char Channel_num)
		{

					unsigned char arrkey[100] = {0};
					for(int i = 0; i< keyLen; i++)
					{
						arrkey[i] = (unsigned char)key[i];
					}
					unsigned char arrplainText_p[1000] = {0};
					for(int i = 0; i< ptLen; i++)
					{
						arrplainText_p[i] = (unsigned char)plainText_p[i];
					}
					unsigned char Cipher_text[1000] = {0};

					unsigned char arrInitvector[100] = {0};
                   for(int i = 0; i< ivLen; i++)
					{
						arrInitvector[i] = (unsigned char)initialisationVector[i];
					}
				   unsigned char arradd[1000] = {0};
					for(int i = 0; i< aadLen; i++)
					{
						arradd[i] = (unsigned char)aad[i];
					}
					unsigned char arrAuthtag[100] = {0};
		
                    unsigned char Encrypt  = m_securityLibEncrypt(encMethod,arrkey,keyLen,arrplainText_p,ptLen,Cipher_text,
					              arrInitvector,ivLen,arradd,aadLen,arrAuthtag,authTagLen,Channel_num);
					for(int i = 0; i< authTagLen; i++)
					{
						authTag[i] = (unsigned char)arrAuthtag[i];
					}
	     			for(int i = 0; i< ptLen; i++)
					{
						cipherText_p[i] = (unsigned char)Cipher_text[i];
					}
			  return Encrypt;

		}
		unsigned char ManagedMath::Class1::p_securityLibDecrypt(unsigned char encMethod,
						         array<byte>^  key,
						         unsigned short keyLen,
						         array<byte>^% plainText_p,
                                 unsigned long  ptLen,
                                  array<byte>^  cipherText_p,
						         array<byte>^ initialisationVector,
						         unsigned short ivLen,
						         array<byte>^ aad,
						         unsigned long aadLen,
						         array<byte>^% authTag,
						         unsigned long authTagLen,
								 unsigned char Channel_num)
		{
			        unsigned char arrkey[100] = {0};
					for(int i = 0; i< keyLen; i++)
					{
						arrkey[i] = (unsigned char)key[i];
					}
					unsigned char arrplainText_p[1000] = {0};

                     unsigned char Cipher_text[1000] = {0};
					for(int i = 0; i< ptLen; i++)
					{
						Cipher_text[i] = (unsigned char)cipherText_p[i];
					}
					unsigned char arrInitvector[100] = {0};
                   for(int i = 0; i< ivLen; i++)
					{
						arrInitvector[i] = (unsigned char)initialisationVector[i];
					}
				   unsigned char arradd[1000] = {0};
					for(int i = 0; i< aadLen; i++)
					{
						arradd[i] = (unsigned char)aad[i];
					}
					unsigned char arrAuthtag[100] = {0};
		
                    unsigned char Decrypt  = m_securityLibDecrypt(encMethod,arrkey,keyLen,arrplainText_p,ptLen,Cipher_text,
					              arrInitvector,ivLen,arradd,aadLen,arrAuthtag,authTagLen,Channel_num);
					for(int i = 0; i< authTagLen; i++)
					{
						authTag[i] = (unsigned char)arrAuthtag[i];
					}
	     			for(int i = 0; i< ptLen; i++)
					{
						plainText_p[i] = (unsigned char)arrplainText_p[i];
					}
			  return Decrypt;

		}




		unsigned char ManagedMath::Class1::p_securityStepwiseEncDec( mbedtls_gcm_context *ctx,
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
							  unsigned char flag)
		{
			return 'A';
		}



		unsigned char ManagedMath::Class1::p_securityLibHash(unsigned char hashMethod,
						  String ^ plainText_p,
                          unsigned short  ptLen,
                           String ^ cipherText_p)
		{
			return 'A';
		}



		 int ManagedMath::Class1::p_securityAESUnwrap( String ^ kek, int n, String ^ cipher,  String ^ plain)
		 {
			return 0;
			 		 
		 }

		 int ManagedMath::Class1::p_securityAESWrap( array<byte>^ kek, array<byte>^ plain,  array<byte>^% cipher)
		 {
                    unsigned char Cipher_text[24] = {0};
			        unsigned char key_p[16] = {0};
					for(int i = 0; i< 16; i++)
					{
						key_p[i] = (unsigned char)kek[i];
					}
					unsigned char plain_p[16] = {0};
					for(int i = 0; i< 16; i++)
					{
						plain_p[i] = (unsigned char)plain[i];
					}
					unsigned char CipherVal = m_securityAESWrap( key_p,plain_p,Cipher_text);
					
                   for(int i = 0; i< 24; i++)
					{
						cipher[i] = (unsigned char)Cipher_text[i];
					}
         

			return CipherVal;

			
			 		 
		 }

