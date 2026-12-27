class Scaffold < Formula
  desc "CLI universel pour générer des projets dans tous les langages"
  homepage "https://github.com/akaletekoffilevis/Scaffolder-CLI"
  version "2.6.0"
  license "MIT"

  on_macos do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-osx-arm64.tar.gz"
      sha256 "PLACEHOLDER_SHA256_ARM64"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-osx-x64.tar.gz"
      sha256 "PLACEHOLDER_SHA256_X64"
    end
  end

  on_linux do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-linux-arm64.tar.gz"
      sha256 "PLACEHOLDER_SHA256_ARM64"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-linux-x64.tar.gz"
      sha256 "PLACEHOLDER_SHA256_X64"
    end
  end

  def install
    bin.install "scaffold"
  end

  test do
    system "#{bin}/scaffold", "--version"
  end
end