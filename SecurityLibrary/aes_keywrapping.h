#include <windows.h>
/*******************************************************/
/**** Function Prototypes - AES key wrap algorithm*****/
/******************************************************/

void bitwise_xor(unsigned char *ina, unsigned char *inb, unsigned char *out);
void get_test_case(      int test_case,
                    unsigned char *tek,
			unsigned char *kek,
			unsigned char *iv);

void xor_128(unsigned char *a, unsigned char *b, unsigned char *out);
void xor_32(unsigned char *a, unsigned char *b, unsigned char *out);
unsigned char sbox(unsigned char a);
void next_key(unsigned char *key, int round);
void byte_sub(unsigned char *in, unsigned char *out);
void shift_row(unsigned char *in, unsigned char *out);
void mix_column(unsigned char *in, unsigned char *out);
void add_round_key( unsigned char *shiftrow_in,
                    unsigned char *mcol_in,
                    unsigned char *block_in,
                    int round,
                    unsigned char *out);
void aes128k128d(unsigned char *key, unsigned char *data, unsigned char *ciphertext);
int aes_wrap(unsigned char *kek, unsigned char *plain, unsigned char *cipher);