pipeline {
  agent {
    kubernetes {
      yaml """
apiVersion: v1
kind: Pod
spec:
  containers:
  - name: kaniko
    image: gcr.io/kaniko-project/executor:debug
    command: ["/busybox/cat"]
    tty: true
    imagePullPolicy: IfNotPresent
    volumeMounts:
    - name: docker-config
      mountPath: /kaniko/.docker
  volumes:
  - name: docker-config
    secret:
      secretName: dockerhub-creds
      items:
        - key: .dockerconfigjson
          path: config.json
"""
    }
  }

  stages {

    stage('Checkout Code') {
      steps {
        git url: 'https://github.com/MubashirAhmmedJamy/GoogleBooks.git',
            branch: 'master',
            credentialsId: 'github-creds'
      }
    }

    stage('Build & Push Docker Image') {
      steps {
        container('kaniko') {
          sh '''
            /kaniko/executor \
              --context=${WORKSPACE} \
              --dockerfile=Dockerfile \
              --destination=mubashirjamy/googlebooks:${BUILD_NUMBER} \
              --destination=mubashirjamy/googlebooks:latest \
              --skip-tls-verify \
              --skip-tls-verify-pull \
              --verbosity=info
          '''
        }
      }
    }
  }
}
