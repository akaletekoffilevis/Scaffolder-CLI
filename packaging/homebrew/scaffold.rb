class Scaffold < Formula
  desc "CLI universel pour générer des projets dans tous les langages"
  homepage "https://github.com/akaletekoffilevis/Scaffolder-CLI"
  version "2.6.0"
  license "MIT"

  on_macos do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-osx-arm64.tar.gz"
      sha256 "5c0c573be5754b9791165f30a92c8807a79bb45d664738859305270450b7c68f"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-osx-x64.tar.gz"
      sha256 "1a5ef6a9b8ac30ba0f6bfa7a090e92379a21c3edea56930f755513d6be903a33"
    end
  end

  on_linux do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-linux-arm64.tar.gz"
      sha256 "4336185799ebff80dfcb4bb815809721befe0dea9fc89f1ff8d9d32bf76ed85b"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.6.0/scaffold-linux-x64.tar.gz"
      sha256 "07980e4396afe3102fb89b15cdb9021f9bd59cefa71ed44e8f76743922e96bca"
    end
  end

  def install
    bin.install "scaffold"
  end

  test do
    system "#{bin}/scaffold", "--version"
  end
end
