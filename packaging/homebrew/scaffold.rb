class Scaffold < Formula
  desc "CLI universel pour générer des projets dans tous les langages"
  homepage "https://github.com/akaletekoffilevis/Scaffolder-CLI"
  version "2.7.0"
  license "MIT"

  on_macos do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-osx-arm64.tar.gz"
      sha256 "bd9f329971a976997746c94d99c4e3bcddaa0ac622f39435750e88ab49ad9050"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-osx-x64.tar.gz"
      sha256 "faff9d0d13adeb37894ccf435b9cb6fd2c67920004c2d19c9b924a548e6b8fa3"
    end
  end

  on_linux do
    if Hardware::CPU.arm?
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-linux-arm64.tar.gz"
      sha256 "f4bbb0e8b6faca85ec99457c78e2355dc2b5b44befb9e978d67c5b9d97bed2bf"
    else
      url "https://github.com/akaletekoffilevis/Scaffolder-CLI/releases/download/v2.7.0/scaffold-linux-x64.tar.gz"
      sha256 "ddd32449e8bed1a6aa639223bf974da467917da02532afdcb2c75991ed36da50"
    end
  end

  def install
    bin.install "scaffold"
  end

  test do
    system "#{bin}/scaffold", "--version"
  end
end
