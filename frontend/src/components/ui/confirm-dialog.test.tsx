import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { useState } from 'react';
import { ConfirmProvider, useConfirm } from './confirm-dialog';

function Harness({ title }: { title?: string }) {
  const confirm = useConfirm();
  const [result, setResult] = useState('bekliyor');
  return (
    <>
      <button
        onClick={async () => {
          const ok = await confirm({ title, description: 'Bu not silinsin mi?' });
          setResult(ok ? 'onaylandı' : 'iptal');
        }}
      >
        Sil
      </button>
      <output>{result}</output>
    </>
  );
}

describe('ConfirmProvider / useConfirm', () => {
  it('shows the dialog and resolves true on confirm', async () => {
    const user = userEvent.setup();
    render(
      <ConfirmProvider>
        <Harness title="Emin misin?" />
      </ConfirmProvider>,
    );

    expect(screen.queryByText('Bu not silinsin mi?')).not.toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Sil' }));
    expect(screen.getByText('Emin misin?')).toBeInTheDocument();
    expect(screen.getByText('Bu not silinsin mi?')).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'Evet, Sil' }));
    expect(await screen.findByText('onaylandı')).toBeInTheDocument();
  });

  it('resolves false on cancel', async () => {
    const user = userEvent.setup();
    render(
      <ConfirmProvider>
        <Harness />
      </ConfirmProvider>,
    );

    await user.click(screen.getByRole('button', { name: 'Sil' }));
    await user.click(screen.getByRole('button', { name: 'Vazgeç' }));
    expect(await screen.findByText('iptal')).toBeInTheDocument();
  });

  it('resolves false when used outside a provider', async () => {
    const user = userEvent.setup();
    render(<Harness />);
    await user.click(screen.getByRole('button', { name: 'Sil' }));
    expect(await screen.findByText('iptal')).toBeInTheDocument();
  });
});
