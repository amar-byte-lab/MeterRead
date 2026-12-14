/****************************************************************************/
/*	File: config.h															*/
/*	Author:																	*/
/*	Created Date:															*/
/*	Last Modified:															*/
/*	Description: 															*/
/****************************************************************************/

#ifndef MBEDTLS_CONFIG_H
#define MBEDTLS_CONFIG_H

#if defined(_MSC_VER) && !defined(_CRT_SECURE_NO_DEPRECATE)
#define _CRT_SECURE_NO_DEPRECATE 1
#endif

#define MBEDTLS_AES_C

/**
 * def MBEDTLS_CIPHER_C
 */
#define MBEDTLS_CIPHER_C

/**
 * def MBEDTLS_GCM_C
 * Enable the Galois/Counter Mode (GCM) for AES.
 */
#define MBEDTLS_GCM_C

/**
 *Enable this to include check_config.h file
 */

//#include "check_config.h"

#endif /* MBEDTLS_CONFIG_H */
