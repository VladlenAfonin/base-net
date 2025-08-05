#!/usr/bin/env bash

set -eu

# INFO: Org information.
SCRIPT_VERSION="0.1.0"
SCRIPT_AUTHOR_NAME="msxmc"
SCRIPT_AUTHOR_EMAIL="-"
SCRIPT_LAST_UPDATE="2025-08-05"
SCRIPT_LICENSE="MIT"
SCRIPT_NOTE="-"
SCRIPT_DESCRIPTION="create code coverage report and serve it over HTTP"

SCRIPT_NAME="$(basename "${0}")"
SCRIPT_DIR="$(dirname "$(readlink -f "${0}")")"
ROOT_DIR="$(dirname "${SCRIPT_DIR}")"

DEFAULT_PORT="8080"

SCRIPT_EXAMPLES=(
    ""
    "-p 8081"
)

help() {
    echo "${SCRIPT_NAME}  ${SCRIPT_VERSION}
(c) ${SCRIPT_AUTHOR_NAME}

$(echo "${SCRIPT_DESCRIPTION}" | fold -sw 80)

$(section "general")
  $(key "license")      ${SCRIPT_LICENSE}
  $(key "last update")  ${SCRIPT_LAST_UPDATE}

$(section "options")
  $(option "-h" "--help")     print help message and exit
  $(option "-v" "--version")  get script version
  $(option "-p" "--port")     set port for hosting.  $(default "${DEFAULT_PORT}")

$(section "examples")
  $(examples "$0" "${SCRIPT_EXAMPLES[@]}")"
}

key() {
    printf "\e[1;34m$1:\e[0m"
}

examples() {
    local script_name="$1"
    shift

    local result=()
    for example in "$@"; do
        result+=("$(printf "${script_name} ${example}")")
    done

    concatn "  " "${result[@]}"
}

option() {
    local result=()
    for option in "$@"; do
        result+=("$(printf "\e[1;34m${option}\e[0m")")
    done

    concat ", " "${result[@]}"
}

section() {
    printf "\e[1;32m$1:\e[0m"
}

required() {
    printf "\e[31mrequired\e[0m"
}

default() {
    printf "\e[90mdefault: $1\e[0m"
}

error() {
    >&2 printf "\e[31merror\e[0m: $1\n"
}

warning() {
    >&2 printf "\e[33mwarning\e[0m: $1\n"
}

info() {
    >&2 printf "\e[34minfo\e[0m: $1\n"
}

concat() {
    local d="${1-}" f="${2-}"

    if shift 2; then
        printf "%s" "${f}" "${@/#/${d}}"
    fi
}

concatn() {
    local d="${1-}" f="${2-}"

    if shift 2; then
        printf "%s\n" "${f}" "${@/#/${d}}"
    fi
}

OS="$(uname -s)"
if [[ "${OS}" == "Darwin" ]]; then
    GETOPT="$(brew --prefix gnu-getopt)/bin/getopt"
    if [[ ! -f "${GETOPT}" ]]; then
        error "gnu-getopt is required on macOS. install with \"brew install gnu-getopt\""
        exit 1
    fi
else
    GETOPT="getopt"
fi

GETOPT_CMD=(
    "${GETOPT}"
    "-o" "hvp:"
    "-l" "help,version,port:"
    "-n" "${SCRIPT_NAME}"
    "--"
    "$@"
)
PARAMS="$(${GETOPT_CMD[@]})"
eval set -- "${PARAMS}"
unset PARAMS

OPTION_PORT="${DEFAULT_PORT}"

while true; do
    case "${1}" in
    "-h" | "--help")
        help
        exit 0
        ;;
    "-v" | "--version")
        echo "${SCRIPT_VERSION}"
        exit 0
        ;;
    "-p" | "--port")
        OPTION_PORT="${2}"
        shift 2
        ;;
    "--")
        shift
        break
        ;;
    *)
        help
        error "invalid argument: ${1}"
        exit 1
        ;;
    esac
done

main() {
    info "creating temporary directory"
    TMP_DIR="$(mktemp -d)"
    info "temporary directory \"${TMP_DIR}\" created"

    RESULTS_DIR="${TMP_DIR}/results"
    REPORT_DIR="${TMP_DIR}/report"

    info "creating directories \"${RESULTS_DIR}\" and \"${REPORT_DIR}\""
    mkdir -p "${RESULTS_DIR}" "${REPORT_DIR}"
    info "directories \"${RESULTS_DIR}\" and \"${REPORT_DIR}\" created"

    pushd "${ROOT_DIR}"
    {
        info "running tests"
        dotnet test \
            --collect "XPlat Code Coverage" \
            --results-directory "${RESULTS_DIR}"
        info "tests run finished"

        info "generating report"
        reportgenerator \
            -reports:"${RESULTS_DIR}/*/*.xml" \
            -targetdir:"${REPORT_DIR}" \
            -reporttypes:Html
        info "report generated"
    }
    popd

    pushd "${REPORT_DIR}"
    {
        info "running the server. access on http://localhost:${OPTION_PORT}"
        python3 -m http.server "${OPTION_PORT}"
        info "server stopped"
    }
    popd

    info "removing temporary directory \"${TMP_DIR}\""
    rm -r "${TMP_DIR}"
    info "temporary directory \"${TMP_DIR}\" removed"
}

main
