/****************************************************************************/
/*	File: cipher_wrap.c															*/
/*	Author:																	*/
/*	Created Date:															*/
/*	Last Modified:															*/
/*	Description: 															*/
/****************************************************************************/

#include "AES128.h"
#include "gcm.h"

#if !defined(MBEDTLS_CONFIG_FILE)
#include "config.h"
#else
//#include MBEDTLS_CONFIG_FILE
#endif

#ifdef MBEDTLS_CIPHER_C
#include "cipher_internal.h"


#ifdef MBEDTLS_CIPHER_NULL_CIPHER 
#include <string.h>
#endif


#ifdef MBEDTLS_GCM_C 

/* shared by all GCM ciphers */
static void *gcm_ctx_alloc( void )
{   
	static mbedtls_aes_context temp_ctx;//BY SHINE
    /*void *ctx = mbedtls_calloc( 1, sizeof( mbedtls_gcm_context ) );

    if( ctx != NULL )
        mbedtls_gcm_init( (mbedtls_gcm_context *) ctx );*/

    return (void*)&temp_ctx;
}

static void gcm_ctx_free( void *ctx )
{
    //mbedtls_gcm_free( ctx );//BY SHINE
    //mbedtls_free( ctx );
}
#endif /* MBEDTLS_GCM_C */

#ifdef MBEDTLS_AES_C 

static int aes_crypt_ecb_wrap( void *ctx, mbedtls_operation_t operation,
        const unsigned char *input, unsigned char *output , unsigned char Channel_num)
{
  AES128_Cipher((unsigned char*) input,
	            (unsigned char*)output,
				Channel_num);
	return 0;
}

#if 0
static int aes_setkey_dec_wrap( void *ctx, const unsigned char *key,
                                unsigned int key_bitlen )
{
    return mbedtls_aes_setkey_dec( (mbedtls_aes_context *) ctx, key, key_bitlen );
}
#endif
static int aes_setkey_enc_wrap( void *ctx, const unsigned char *key,
                                unsigned int key_bitlen, unsigned char Channel_num )
{
	AES128_KeyExpansion(key ,Channel_num);
	return 0;
}

static void * aes_ctx_alloc( void )
{
	static mbedtls_aes_context ctxx;
    //mbedtls_aes_context *aes = mbedtls_calloc( 1, sizeof( mbedtls_aes_context ) );

    //if( aes == NULL )
    //    return( NULL );

    //mbedtls_aes_init( aes );

    //return( aes );
	return (void *)&ctxx;
}

static void aes_ctx_free( void *ctx )
{
    //mbedtls_aes_free( (mbedtls_aes_context *) ctx );
    //mbedtls_free( ctx );
}

static const mbedtls_cipher_base_t aes_info = {
    MBEDTLS_CIPHER_ID_AES,
    aes_crypt_ecb_wrap,
#ifdef MBEDTLS_CIPHER_MODE_CBC 
    aes_crypt_cbc_wrap,
#endif
#ifdef MBEDTLS_CIPHER_MODE_CFB 
    aes_crypt_cfb128_wrap,
#endif
#ifdef MBEDTLS_CIPHER_MODE_CTR 
    aes_crypt_ctr_wrap,
#endif
#ifdef MBEDTLS_CIPHER_MODE_STREAM 
    NULL,
#endif
    aes_setkey_enc_wrap,
	NULL,	//    aes_setkey_dec_wrap,
    aes_ctx_alloc,
    aes_ctx_free
};

static const mbedtls_cipher_info_t aes_128_ecb_info = {
    MBEDTLS_CIPHER_AES_128_ECB,
    MBEDTLS_MODE_ECB,
    128,
    "AES-128-ECB",
    16,
    0,
    16,
    &aes_info
};

static const mbedtls_cipher_info_t aes_192_ecb_info = {
    MBEDTLS_CIPHER_AES_192_ECB,
    MBEDTLS_MODE_ECB,
    192,
    "AES-192-ECB",
    16,
    0,
    16,
    &aes_info
};

static const mbedtls_cipher_info_t aes_256_ecb_info = {
    MBEDTLS_CIPHER_AES_256_ECB,
    MBEDTLS_MODE_ECB,
    256,
    "AES-256-ECB",
    16,
    0,
    16,
    &aes_info
};

#ifdef MBEDTLS_GCM_C 
static int gcm_aes_setkey_wrap( void *ctx, const unsigned char *key,
                                unsigned int key_bitlen , unsigned char Channel_num)
{
    return mbedtls_gcm_setkey( (mbedtls_gcm_context *) ctx, MBEDTLS_CIPHER_ID_AES,
                     key, key_bitlen , Channel_num);
}

static const mbedtls_cipher_base_t gcm_aes_info = {
    MBEDTLS_CIPHER_ID_AES,
    NULL,
#ifdef MBEDTLS_CIPHER_MODE_CBC 
    NULL,
#endif
#ifdef MBEDTLS_CIPHER_MODE_CFB 
    NULL,
#endif
#ifdef MBEDTLS_CIPHER_MODE_CTR 
    NULL,
#endif
#ifdef MBEDTLS_CIPHER_MODE_STREAM 
    NULL,
#endif
    gcm_aes_setkey_wrap,
    gcm_aes_setkey_wrap,
    gcm_ctx_alloc,
    gcm_ctx_free,
};

static const mbedtls_cipher_info_t aes_128_gcm_info = {
    MBEDTLS_CIPHER_AES_128_GCM,
    MBEDTLS_MODE_GCM,
    128,
    "AES-128-GCM",
    12,
    MBEDTLS_CIPHER_VARIABLE_IV_LEN,
    16,
    &gcm_aes_info
};

static const mbedtls_cipher_info_t aes_192_gcm_info = {
    MBEDTLS_CIPHER_AES_192_GCM,
    MBEDTLS_MODE_GCM,
    192,
    "AES-192-GCM",
    12,
    MBEDTLS_CIPHER_VARIABLE_IV_LEN,
    16,
    &gcm_aes_info
};

static const mbedtls_cipher_info_t aes_256_gcm_info = {
    MBEDTLS_CIPHER_AES_256_GCM,
    MBEDTLS_MODE_GCM,
    256,
    "AES-256-GCM",
    12,
    MBEDTLS_CIPHER_VARIABLE_IV_LEN,
    16,
    &gcm_aes_info
};
#endif /* MBEDTLS_GCM_C */
#endif /* MBEDTLS_AES_C */



const mbedtls_cipher_definition_t mbedtls_cipher_definitions[] =
{
#ifdef MBEDTLS_AES_C 
    { MBEDTLS_CIPHER_AES_128_ECB,          &aes_128_ecb_info },
    { MBEDTLS_CIPHER_AES_192_ECB,          &aes_192_ecb_info },
    { MBEDTLS_CIPHER_AES_256_ECB,          &aes_256_ecb_info },
#ifdef MBEDTLS_GCM_C
    { MBEDTLS_CIPHER_AES_128_GCM,          &aes_128_gcm_info },
    { MBEDTLS_CIPHER_AES_192_GCM,          &aes_192_gcm_info },
    { MBEDTLS_CIPHER_AES_256_GCM,          &aes_256_gcm_info },
#endif/* MBEDTLS_GCM_C */
#endif /* MBEDTLS_AES_C */

    { MBEDTLS_CIPHER_NONE, NULL }
};

#define NUM_CIPHERS sizeof mbedtls_cipher_definitions / sizeof mbedtls_cipher_definitions[0]
int mbedtls_cipher_supported[NUM_CIPHERS];

#endif /* MBEDTLS_CIPHER_C */
