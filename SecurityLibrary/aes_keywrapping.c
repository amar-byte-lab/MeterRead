#include <windows.h>
#include <conio.h>
#include <stdlib.h>
#include <stdio.h>
#include "aes_keywrapping.h"
#include "../AES128.h"
/*Master key and Iv used for AES-128 wrap algorithm*/
unsigned char master_KEK[16] = {0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0a, 0x0b, 0x0c, 0x0d, 0x0e, 0x0f};
unsigned char aes_wrap_iv[ 8] =
{
 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6, 0xa6
};

/*****************************/
/******** SBOX Table *********/
/*****************************/
void xor_128(unsigned char *a, unsigned char *b, unsigned char *out)
{
    int i;
    for (i=0;i<16; i++)
    {
        out[i] = a[i] ^ b[i];
    }
}

void xor_32(unsigned char *a, unsigned char *b, unsigned char *out)
{
    int i;
    for (i=0;i<4; i++)
    {
        out[i] = a[i] ^ b[i];
    }
}
unsigned char sbox(unsigned char a)
{
    return sbox_table[(int)a];
}

void next_key(unsigned char *key, int round)
{
    unsigned char rcon;
    unsigned char sbox_key[4];
    unsigned char rcon_table[12] =
    {
        0x01, 0x02, 0x04, 0x08, 0x10, 0x20, 0x40, 0x80,
        0x1b, 0x36, 0x36, 0x36
    };

    sbox_key[0] = sbox(key[13]);
    sbox_key[1] = sbox(key[14]);
    sbox_key[2] = sbox(key[15]);
    sbox_key[3] = sbox(key[12]);

    rcon = rcon_table[round];

    xor_32(&key[0], sbox_key, &key[0]);
    key[0] = key[0] ^ rcon;

    xor_32(&key[4], &key[0], &key[4]);
    xor_32(&key[8], &key[4], &key[8]);
    xor_32(&key[12], &key[8], &key[12]);
}

void byte_sub(unsigned char *in, unsigned char *out)
{
    int i;
    for (i=0; i< 16; i++)
    {
        out[i] = sbox(in[i]);
    }
}

void shift_row(unsigned char *in, unsigned char *out)
{
    out[0] =  in[0];
    out[1] =  in[5];
    out[2] =  in[10];
    out[3] =  in[15];
    out[4] =  in[4];
    out[5] =  in[9];
    out[6] =  in[14];
    out[7] =  in[3];
    out[8] =  in[8];
    out[9] =  in[13];
    out[10] = in[2];
    out[11] = in[7];
    out[12] = in[12];
    out[13] = in[1];
    out[14] = in[6];
    out[15] = in[11];
}

void mix_column(unsigned char *in, unsigned char *out)
{
    int i;
    unsigned char add1b[4];
    unsigned char add1bf7[4];
    unsigned char rotl[4];
    unsigned char swap_halfs[4];
    unsigned char andf7[4];
    unsigned char rotr[4];
    unsigned char temp[4];
    unsigned char tempb[4];

    for (i=0 ; i<4; i++)
    {
        if ((in[i] & 0x80)== 0x80)
            add1b[i] = 0x1b;
        else
            add1b[i] = 0x00;
    }

    swap_halfs[0] = in[2];    /* Swap halfs */
    swap_halfs[1] = in[3];
    swap_halfs[2] = in[0];
    swap_halfs[3] = in[1];

    rotl[0] = in[3];        /* Rotate left 8 bits */
    rotl[1] = in[0];
    rotl[2] = in[1];
    rotl[3] = in[2];

    andf7[0] = in[0] & 0x7f;
    andf7[1] = in[1] & 0x7f;
    andf7[2] = in[2] & 0x7f;
    andf7[3] = in[3] & 0x7f;

    for (i = 3; i>0; i--)    /* logical shift left 1 bit */
    {
        andf7[i] = andf7[i] << 1;
        if ((andf7[i-1] & 0x80) == 0x80)
        {
            andf7[i] = (andf7[i] | 0x01);
        }
    }
    andf7[0] = andf7[0] << 1;
    andf7[0] = andf7[0] & 0xfe;

    xor_32(add1b, andf7, add1bf7);

    xor_32(in, add1bf7, rotr);

    temp[0] = rotr[0];         /* Rotate right 8 bits */
    rotr[0] = rotr[1];
    rotr[1] = rotr[2];
    rotr[2] = rotr[3];
    rotr[3] = temp[0];

    xor_32(add1bf7, rotr, temp);
    xor_32(swap_halfs, rotl,tempb);
    xor_32(temp, tempb, out);
}


/*************************************************************/
/* aes128k128d()                                             */
/* Performs a 128 bit AES encrypt with                       */
/* 128 bit data.                                             */
/*************************************************************/
void aes128k128d(unsigned char *key, unsigned char *data, unsigned char *ciphertext)
{
    int round;
    int i;
    unsigned char intermediatea[16];
    unsigned char intermediateb[16];
    unsigned char round_key[16];

    for(i=0; i<16; i++) round_key[i] = key[i];

    for (round = 0; round < 11; round++)
    {
        if (round == 0)
        {
            xor_128(round_key, data, ciphertext);
            next_key(round_key, round);         
        }
        else if (round == 10)
        {
            byte_sub(ciphertext, intermediatea);
            shift_row(intermediatea, intermediateb);
            xor_128(intermediateb, round_key, ciphertext);          
        }
        else    /* 1 - 9 */
        {
            byte_sub(ciphertext, intermediatea);
            shift_row(intermediatea, intermediateb);
            mix_column(&intermediateb[0], &intermediatea[0]);
            mix_column(&intermediateb[4], &intermediatea[4]);
            mix_column(&intermediateb[8], &intermediatea[8]);
            mix_column(&intermediateb[12], &intermediatea[12]);
            xor_128(intermediatea, round_key, ciphertext);
            next_key(round_key, round);
        }
    }

}



/*
 * Function: aes_wrap
 * Description:AES 128 key wrap algorithm
 * Arguments:
 *  kek   - master KEK
 * plain - plain key which is to be wrapped
 * cipher - wrapped key
 * Returns: int
 *  0 -Success
 *  1- Failure
 */
int aes_wrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher)
{
    int i;
    int j;
    int k;
    unsigned char *tek;
    unsigned char *iv;

    unsigned char aes_input[16];
    unsigned char aes_output[16];

    unsigned char a_r[24];
    unsigned char *a;
    unsigned char *r1;
    unsigned char *r2;
    unsigned char t;

    a = cipher;	  /* a is the 64 lower bits of a_r  */
    r1 = cipher+8;   /* r1 is the middle 64 bits of a_r */
    r2 = cipher+16;  /* r2 is the upper 64 bits of a_r   */
    tek = plain;
	iv  = aes_wrap_iv ; 
	
	/* Transfer tek and IV into the input vector */
	for (i=0;i<8;i++)
	{
		r1[i]=tek[i];
		r2[i]=tek[i+8];
		a[i]=iv[i];
	}

	t = 0x01;
	for (k=0; k<6; k++)
	{
		for (j=0;j<8;j++)
		{
			aes_input[j]=a[j];
			aes_input[j+8]=r1[j];
		}
		aes128k128d(kek, aes_input, aes_output);
		for(i=0;i<8;i++)
		{
			r1[i] = aes_output[i+8];
			a[i] = aes_output[i];
		}
		a[7] = a[7]^t;
		t++;
		for (j=0;j<8;j++)
		{
			aes_input[j]=a[j];
			aes_input[j+8]=r2[j];
		}
		aes128k128d(kek, aes_input, aes_output);
		for(i=0;i<8;i++)
		{
			a[i] = aes_output[i];
			r2[i] = aes_output[i+8];
		}
		a[7] = a[7]^t;
		t++;
	}
    return 0;
}