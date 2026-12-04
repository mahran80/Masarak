#!/usr/bin/env node
/**
 * Masarak Supplementary Secret Scanner (scan-secrets.mjs)
 * 
 * Purpose:
 *   Deterministic zero-dependency regex and heuristic scanner to prevent
 *   accidental commit or publication of credentials, API keys, private keys,
 *   connection strings, and high-entropy secrets.
 * 
 * Limitations:
 *   This is a supplementary script; it does not replace compiled enterprise
 *   AST/entropy scanners (e.g. Gitleaks or TruffleHog), but ensures continuous
 *   automated pre-commit verification without external binary dependencies.
 */

import fs from 'node:fs';
import path from 'node:path';
import { execSync } from 'node:child_process';

const SECRET_PATTERNS = [
  { name: 'Private Key Block', regex: /-----BEGIN (?:RSA|EC|DSA|OPENSSH|PRIVATE) KEY-----/ },
  { name: 'Stripe Live Secret Key', regex: /sk_live_[0-9a-zA-Z]{24,}/ },
  { name: 'Stripe Webhook Secret', regex: /whsec_[0-9a-zA-Z]{32,}/ },
  { name: 'GitHub Personal Access Token', regex: /gh[pousr]_[A-Za-z0-9_]{36,}/ },
  { name: 'Google API / OAuth Key', regex: /AIza[0-9A-Za-z-_]{35}/ },
  { name: 'Generic Password Assignment', regex: /(?:"(?:password|pwd|admin_password)"|(?:password|pwd|admin_password))\s*[:=]\s*["'](?![${\[<])[^"'\r\n]{8,}["']/i },
  { name: 'SQL Server Password in Connection String', regex: /Password\s*=\s*(?![${\[<])[^;\r\n"']{6,}/i },
  { name: 'Hardcoded JWT Secret', regex: /(?:"(?:JwtSettings:Key|Jwt:SecretKey|TokenKey)"|(?:JwtSettings:Key|Jwt:SecretKey|TokenKey))\s*[:=]\s*["'][^"'\r\n]{16,}["']/i },
  { name: 'Agora Certificate / Secret', regex: /(?:"(?:Agora:AppCertificate|AppCertificate)"|(?:Agora:AppCertificate|AppCertificate))\s*[:=]\s*["'][0-9a-fA-F]{32}["']/i },
  { name: 'Gmail SMTP App Password', regex: /(?:smtp|pass|pwd|mail|auth|secret).*?\b[a-z]{4}\s+[a-z]{4}\s+[a-z]{4}\s+[a-z]{4}\b/i }
];

const IGNORED_PATHS = [
  'node_modules',
  '.git',
  'bin',
  'obj',
  'dist',
  'scratch',
  'skills-lock.json',
  'package-lock.json',
  'scan-secrets.mjs'
];

function isIgnored(filePath, targetRoot) {
  const rel = targetRoot ? path.relative(targetRoot, filePath) : filePath;
  const normalized = rel.replace(/\\/g, '/');
  const segments = normalized.split('/').filter(Boolean);
  const baseName = path.basename(normalized);
  if (IGNORED_PATHS.includes(baseName)) return true;
  return segments.some(seg => IGNORED_PATHS.includes(seg));
}

function redactSnippet(text) {
  if (!text) return '';
  return text
    .replace(/(sk_live_)[0-9a-zA-Z]{6,}/g, '$1****************')
    .replace(/(whsec_)[0-9a-zA-Z]{6,}/g, '$1****************')
    .replace(/(gh[pousr]_)[A-Za-z0-9_]{6,}/g, '$1****************')
    .replace(/(AIza)[0-9A-Za-z-_]{6,}/g, '$1****************')
    .replace(/(Password\s*=\s*)([^;\r\n"']+)/gi, '$1********')
    .replace(/((?:"(?:password|pwd|admin_password)"|(?:password|pwd|admin_password))\s*[:=]\s*["'])([^"'\r\n]+)(["'])/gi, '$1********$3')
    .replace(/((?:"(?:JwtSettings:Key|Jwt:SecretKey|TokenKey)"|(?:JwtSettings:Key|Jwt:SecretKey|TokenKey))\s*[:=]\s*["'])([^"'\r\n]+)(["'])/gi, '$1********$3')
    .replace(/((?:"(?:Agora:AppCertificate|AppCertificate)"|(?:Agora:AppCertificate|AppCertificate))\s*[:=]\s*["'])([^"'\r\n]+)(["'])/gi, '$1********$3')
    .replace(/(\b[a-z]{4}\s+[a-z]{4}\s+[a-z]{4}\s+[a-z]{4}\b)/gi, '**** **** **** ****');
}

const PLACEHOLDER_PATTERNS = [
  'canary-test-placeholder',
  'YOUR_API_KEY',
  'mock-test-secret-fixture',
  'REPLACE_IN_PRODUCTION',
  'placeholder',
  'CHANGE_ME'
];

function isPlaceholder(value) {
  return PLACEHOLDER_PATTERNS.some(p => value.includes(p));
}

function scanContent(content, sourceName) {
  const findings = [];
  const lines = content.split(/\r?\n/);

  for (let i = 0; i < lines.length; i++) {
    const line = lines[i];

    for (const pattern of SECRET_PATTERNS) {
      const match = line.match(pattern.regex);
      if (match) {
        // Scope placeholder exemption strictly to the matched token value, not the entire line
        if (isPlaceholder(match[0])) {
          continue;
        }

        // Redact BEFORE truncating to avoid chopping off closing quotes
        const redacted = redactSnippet(line).trim();
        findings.push({
          source: sourceName,
          line: i + 1,
          rule: pattern.name,
          snippet: redacted.length > 100 ? redacted.substring(0, 97) + '...' : redacted
        });
      }
    }
  }

  return findings;
}

function scanDiff(targetDir) {
  try {
    const diff = execSync('git diff HEAD', { cwd: targetDir, encoding: 'utf8', maxBuffer: 10 * 1024 * 1024 });
    const findings = [];
    const diffLines = diff.split(/\r?\n/);
    let currentFile = 'unknown';

    for (let i = 0; i < diffLines.length; i++) {
      const line = diffLines[i];
      if (line.startsWith('+++ b/')) {
        currentFile = line.substring(6);
      } else if (line.startsWith('+') && !line.startsWith('+++')) {
        const addedContent = line.substring(1);
        if (isIgnored(currentFile, targetDir)) continue;

        for (const pattern of SECRET_PATTERNS) {
          const match = addedContent.match(pattern.regex);
          if (match) {
            if (isPlaceholder(match[0])) continue;

            const redacted = redactSnippet(addedContent).trim();
            findings.push({
              source: `diff:${currentFile}`,
              line: i + 1,
              rule: pattern.name,
              snippet: redacted.length > 100 ? redacted.substring(0, 97) + '...' : redacted
            });
          }
        }
      }
    }
    return findings;
  } catch (err) {
    console.error(`[scan-secrets] [ERROR] Failed to execute git diff in '${targetDir}': ${err.message}`);
    process.exit(2);
  }
}

function scanDirectory(targetDir) {
  if (!fs.existsSync(targetDir)) {
    console.error(`[scan-secrets] [ERROR] Target path does not exist: '${targetDir}'`);
    process.exit(2);
  }

  const stat = fs.statSync(targetDir);
  if (stat.isFile()) {
    try {
      const content = fs.readFileSync(targetDir, 'utf8');
      return scanContent(content, targetDir);
    } catch (err) {
      console.error(`[scan-secrets] [ERROR] Cannot read file '${targetDir}': ${err.message}`);
      process.exit(2);
    }
  }

  const findings = [];

  function traverse(dir) {
    let entries;
    try {
      entries = fs.readdirSync(dir, { withFileTypes: true });
    } catch (err) {
      console.error(`[scan-secrets] [ERROR] Cannot read directory '${dir}': ${err.message}`);
      process.exit(2);
    }

    for (const entry of entries) {
      const fullPath = path.join(dir, entry.name);
      if (isIgnored(fullPath, targetDir)) continue;

      if (entry.isDirectory()) {
        traverse(fullPath);
      } else if (entry.isFile()) {
        // Skip binary extensions
        const ext = path.extname(entry.name).toLowerCase();
        if (['.dll', '.exe', '.pdb', '.png', '.jpg', '.jpeg', '.gif', '.ico', '.zip', '.tar', '.gz'].includes(ext)) {
          continue;
        }

        try {
          const content = fs.readFileSync(fullPath, 'utf8');
          const fileFindings = scanContent(content, fullPath);
          findings.push(...fileFindings);
        } catch (err) {
          console.error(`[scan-secrets] [ERROR] Cannot read file '${fullPath}': ${err.message}`);
          process.exit(2);
        }
      }
    }
  }

  traverse(targetDir);
  return findings;
}

// CLI entry point
const args = process.argv.slice(2);
const mode = args.includes('--diff') ? 'diff' : 'dir';
const targetDir = args.find(a => !a.startsWith('--')) || process.cwd();

console.log(`[scan-secrets] Starting scan in mode '${mode}' on target: ${targetDir}`);
const findings = mode === 'diff' ? scanDiff(targetDir) : scanDirectory(targetDir);

if (findings.length === 0) {
  console.log(`[scan-secrets] [PASS] Zero secrets or sensitive credentials detected.`);
  process.exit(0);
} else {
  console.error(`[scan-secrets] [FAIL] Found ${findings.length} potential secret(s):`);
  findings.forEach((f, idx) => {
    console.error(`  ${idx + 1}. [${f.rule}] ${f.source}:${f.line} -> "${f.snippet}"`);
  });
  process.exit(1);
}
