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

#ifndef TOMCRYPT_HASH_H_
#define TOMCRYPT_HASH_H_

#ifdef __cplusplus
extern "C" {
#endif

#define BLOCK_SIZE 64
#include "tomcrypt_macros.h"



 /* ---- HASH FUNCTIONS ---- */
struct sha1_state {
    ulong64 length;
    unsigned long state[5];
	unsigned long curlen;
    unsigned char buf[64];
};

struct md5_state {
    ulong64 length;
    unsigned long state[4];
	unsigned long curlen;
    unsigned char buf[64];
};

 /* ---- HASH FUNCTIONS ---- */
typedef union Hash_state {
    char dummy[1];
    struct sha1_state   sha1;
	struct md5_state    md5;
    void *data;
} hash_state;


/** hash descriptor */
extern  struct ltc_hash_descriptor {
    /** name of hash */
    char *name;
    /** internal ID */
    unsigned char ID;
    /** Size of digest in octets */
    unsigned long hashsize;
    /** Input block size in octets */
    unsigned long blocksize;

} hash_descriptor[];

/* $Source: /cvs/libtom/libtomcrypt/src/headers/tomcrypt_hash.h,v $ */
/* $Revision: 1.22 $ */
/* $Date: 2007/05/12 14:32:35 $ */
#ifdef __cplusplus
   }
#endif

#endif
