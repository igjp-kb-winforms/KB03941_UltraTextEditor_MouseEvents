# UltraTextEditor でマウスイベント(MouseDown など)を捕捉する

UltraTextEditor のマウスイベント (`MouseDown`、`MouseUp`、`Click`、`DoubleClick`) を捕捉するサンプルです。
UltraTextEditor では、クリック操作を受け取るのは UltraTextEditor 自身ではなく、その内側のエディターです。
そのため、`ControlAdded` イベントで内側のコントロールにイベントハンドラーを登録し、`ControlRemoved` イベントで解除します。

詳しい解説は、KB 記事「[UltraTextEditor でマウスイベント(MouseDown など)を捕捉する](https://kb.jp.infragistics.com/?p=3941)」を参照してください。

## ポイント

- [Form1.cs](UltraTextEditor_MouseEvents_CS/Form1.cs): `ultraTextEditor1_ControlAdded` と `ultraTextEditor1_ControlRemoved` で、内側のコントロールのマウスイベントを登録・解除しています。`Control_MouseDown` は押されたボタンを `Debug.WriteLine` で出力します。

## 実行方法

Visual Studio でソリューション `UltraTextEditor_MouseEvents_CS.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 です。
Infragistics Windows Forms v20.1 のアセンブリ (`Infragistics4.*.v20.1`) への参照が必要です。サンプルには含まれていないため、該当する版の製品をインストールするか、参照を設定し直してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
