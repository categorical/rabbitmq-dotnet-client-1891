#!/bin/sh
set -eu

if ! command -v curl>/dev/null;then
echo 'Depends on `curl`'>&2
fi

nreq=200

time seq $nreq|xargs -P$nreq -I{} curl '127.0.0.1:5400'
