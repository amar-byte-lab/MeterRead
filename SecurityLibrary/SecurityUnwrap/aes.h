/*
 * AES functions
 * Copyright (c) 2003-2006, Jouni Malinen <j@w1.fi>
 *
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the GNU General Public License version 2 as
 * published by the Free Software Foundation.
 *
 * Alternatively, this software may be distributed under the terms of BSD
 * license.
 *
 * See README and COPYING for more details.
 */

#ifndef AESDEC_H
#define AESDEC_H
#include <stdlib.h>
typedef unsigned char u8;

typedef unsigned short u16;

typedef unsigned long u32;

typedef unsigned long long u64;

//typedef unsigned long size_t;

#define AES_BLOCK_SIZE 16


void * aes_decrypt_init(u32 rk[],const u8 *key, size_t len);
void aes_decrypt(void *ctx, const u8 *crypt, u8 *plain);

#endif /* AES_H */

