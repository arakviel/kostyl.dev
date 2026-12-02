export default defineAppConfig({
    header: {
        title: 'kostyl.dev',
        logo: {
            light: '/logo-light.svg',
            dark: '/logo-dark.svg',
            wordmark: {
                light: '/logo-wordmark-light.svg',
                dark: '/logo-wordmark-dark.svg',
            },
            display: 'wordmark',
            favicon: '/favicon.svg',
            alt: 'kostyl.dev',
            class: 'h-7 w-auto',
        },
    },
    docus: {
        title: 'kostyl.dev',
        description: 'Майбутній сайт по навчальним матеріалами по програмуванню (в розробці)',
        url: 'https://kostyl.dev',

        github: {
            owner: 'arakviel',
            repo: 'kostyl.dev',
            branch: 'main',
            edit: true,
        },
    },
    ui: {
        colors: {
            primary: 'blue',
            secondary: 'green',
            neutral: 'zinc',
        },
    },
})
