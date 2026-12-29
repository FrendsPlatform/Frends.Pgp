# Changelog

## [2.2.0] - 2026-12-29

### Changed

- Changed the default encryption algorithm from CAST5 to AES-256. Existing processes retain their stored algorithm values and are unaffected; legacy algorithms remain selectable for compatibility.

## [2.1.0] - 2026-07-24

### Changed

- Updated package copyright metadata to comply with Frends standards.

## [2.0.0] - 2026-07-16

### Added

- Support public keys provided directly as a string during encryption
- Support signing private keys provided directly as a string, including Utf8 and Legacy passphrase handling

### Changed

- Renamed 'PrivateKeyPassword' to 'PrivateKeyPassphrase'
- Renamed 'PrivateKeyFile' to 'PrivateKeyPath' 

## [1.0.0] - 2025-12-12

### Added

- Initial implementation
