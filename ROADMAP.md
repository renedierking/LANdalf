# LANdalf Roadmap

## Vision

LANdalf aims to be the most intuitive and feature-rich Wake-on-LAN management platform for modern networks. We're committed to simplicity, reliability, and open-source excellence.

## Current Status: v1.2.0 (Released)

Version 1.2.0 was released on 2026-12-20. See the [Changelog](CHANGELOG.md) for all details.

---

## Released

### v1.2.0 New Frontend & Security

- [x] **New Web Interface**: Rewritten in Svelte, every device is a switch that lights up when the device is online
- [x] **Device Search**: Find devices with a search field
- [x] **System Theme**: Light or dark mode follows the system until you choose one
- [x] **Security Hardening**: Origin check, rate limiting, stricter input validation, API reachable only through the UI

### v1.1

- [x] **Status Monitoring**: Ping-based device status checks
- [x] **Device Groups**: Organize devices into categories (e.g., "Gaming", "Work", "Media Server")
- [x] **Scheduled Wake**: Wake devices once or on selected weekdays
- [x] **Device History**: Track online, offline and wake events with timestamps

---

## Planned Features

### v1.3.0 Polish & Accessibility

- [ ] **Enhanced Status Monitoring**: Improve beyond basic ping
- [ ] **Device Notes/Description**: Free-text notes field per device (firmware version, location, owner)
- [ ] **Theme Customization**: Additional UI themes beyond current dark/light modes
- [ ] **Bulk Operations**: Wake multiple devices with a single action
- [ ] **Import/Export**: Backup and restore device configurations
- [ ] **Network Auto-Discovery**: ARP scan or mDNS discovery to suggest devices for import, reducing manual MAC entry errors

### v1.4.0 Security & Integrations

- [ ] **User Management**: Multi-user support with role-based access control (Admin/User)
- [ ] **API Token Authentication**: Secure API access for third-party integrations
- [ ] **Notification Alerts**: Webhook or email when a device goes offline unexpectedly or fails to wake after N attempts (ties into Device History)
- [ ] **Grafana / Metrics Endpoint**: Expose Prometheus-compatible metrics (online device count, ping latency averages, wake success rate) for home-lab monitoring stacks

### v1.5.0 Advanced Features

- [ ] **Health Dashboard**: Summary page showing online/offline device counts, recent wake activity, and per-group uptime percentages (builds on Device History + Groups)
- [ ] **Remote Shutdown/Sleep**: Complement WoL with SSH or WMI-based shutdown commands (opt-in per device), making it a full power lifecycle manager
- [ ] **Expanded Real-Time Events**: broadcast schedule triggers, wake attempts, and group changes via SignalR

### v2.0.0 (Future Vision)

- [ ] **Mobile Native Apps**: Dedicated iOS and Android applications
- [ ] **VPN Support**: Remote WoL capabilities beyond local network
- [ ] **Automation Rules**: Conditional device wake triggers (e.g., "wake on demand if online")
- [ ] **Integration Ecosystem**: Webhooks, IFTTT support, Home Assistant integration
- [ ] **Advanced Monitoring**: Power consumption tracking and device analytics
- [ ] **Cloud Sync**: Optional cloud backup of device configurations

---

## Enhancement Areas

### Performance

- Implement caching for frequently accessed data
- Database query optimization
- UI rendering performance improvements

### Security

- HTTPS enforcement in production
- Security audit and penetration testing

### Documentation

- Comprehensive API documentation with examples
- Video tutorials for common tasks
- Troubleshooting guides by platform
- Architecture deep-dive documentation

### Community

- Plugin/extension system for developers
- Community contributions process refinement
- Regular release cycle and communication

---

## Known Limitations

- **Local Network Only**: Currently requires devices on the same network (no remote WoL via VPN)
- **Single Network Segment**: Designed for single broadcast domain
- **No Persistence Beyond Single Node**: No built-in clustering or HA setup
- **Basic BIOS Requirements**: Depends on device BIOS support for Wake-on-LAN

---

## How to Contribute

We welcome community feedback and contributions! Check the following:

- **Report Bugs and Request Features**: [GitHub Issues](https://github.com/renedierking/LANdalf/issues)
- **Contribute Code**: See [CONTRIBUTING.md](CONTRIBUTING.md)

---

## Release Schedule

We aim for quarterly releases with the following pattern:

- **Major Version (v1.0 → v2.0)**: Breaking changes, significant feature sets (12-18 months)
- **Minor Version (v1.0 → v1.1)**: New features, enhancements (3-4 months)
- **Patch Version (v1.0 → v1.0.1)**: Bug fixes, security patches (as needed)

---

## Questions?

- 🐛 **Questions, Ideas and Bugs**: Open an [Issue](https://github.com/renedierking/LANdalf/issues)
- 🔒 **Security**: See [SECURITY.md](SECURITY.md) for vulnerability reporting
