"""Локальная замена TransferSimulator.exe для проверки модуля 6.

Отдаёт GET /TransferSimulator/inn в формате {"value": "<ИНН>"}.
По умолчанию возвращается корректный 12-значный ИНН.
Порт и ИНН можно переопределить переменными окружения:
    TRANSFER_PORT (по умолчанию 4444)
    TRANSFER_INN  (по умолчанию 770123456703)
"""
import json
import os
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

PORT = int(os.environ.get("TRANSFER_PORT", "4444"))
INN = os.environ.get("TRANSFER_INN", "770123456703")


class Handler(BaseHTTPRequestHandler):
    def do_GET(self) -> None:  # noqa: N802 - имя метода задано http.server
        if self.path.rstrip("/") != "/TransferSimulator/inn":
            self.send_error(404, "Not Found")
            return

        payload = json.dumps({"value": INN}, ensure_ascii=False).encode("utf-8")
        self.send_response(200)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(payload)))
        self.end_headers()
        self.wfile.write(payload)

    def log_message(self, fmt: str, *args: object) -> None:
        print(f"[mock-transfer-simulator] {self.address_string()} - {fmt % args}")


if __name__ == "__main__":
    print(f"Mock TransferSimulator: http://localhost:{PORT}/TransferSimulator/inn -> {INN}")
    ThreadingHTTPServer(("127.0.0.1", PORT), Handler).serve_forever()
