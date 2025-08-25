#ifndef SERIALBACKEND_H
#define SERIALBACKEND_H

#include <stdint.h>

// Définition d'un "backend" série
struct SerialBackend {
    int16_t (*readChar)();             // Lire 1 caractère dispo, -1 sinon
    void (*sendChar)(char c);          // Envoyer 1 caractère
    void (*sendString)(const char* s); // Envoyer une chaîne
};

#endif
